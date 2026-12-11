#!/usr/bin/env python3

import json
from pathlib import Path

from rich import box
from rich.console import Console
from rich.panel import Panel
from rich.prompt import IntPrompt, Prompt
from rich.table import Table
from rich.text import Text


TODO_FILE = Path("todos.json")


def load_tasks():
    if not TODO_FILE.exists():
        return []

    with TODO_FILE.open("r", encoding="utf-8") as file:
        return json.load(file)


def save_tasks(tasks):
    with TODO_FILE.open("w", encoding="utf-8") as file:
        json.dump(tasks, file, indent=2)


def show_dashboard(console, tasks):
    console.print(
        Panel(
            "[bold white]SPACE MISSION CONTROL[/bold white]\n"
            "[dim]Your personal flight plan, across the final frontier.[/dim]",
            border_style="bright_blue",
            padding=(1, 3),
        )
    )

    table = Table(box=box.ROUNDED, border_style="blue", header_style="bold cyan")
    table.add_column("#", justify="right", style="dim", width=3)
    table.add_column("Mission")
    table.add_column("Status", justify="center")

    for index, task in enumerate(tasks, start=1):
        status = (
            Text("LANDED", style="bold green")
            if task["done"]
            else Text("IN FLIGHT", style="bold yellow")
        )
        table.add_row(str(index), Text(task["title"]), status)

    if not tasks:
        table.add_row("-", Text("No missions on the flight plan.", style="dim"), "-")

    console.print(Panel(table, title="Flight Plan", border_style="cyan"))


def add_task(console, tasks):
    title = Prompt.ask("[bold cyan]Mission name[/]", console=console).strip()
    if title:
        tasks.append({"title": title, "done": False})
        save_tasks(tasks)
        console.print("[green]Mission added to the flight plan.[/]")


def select_task(console, tasks):
    if not tasks:
        console.print("[dim]There are no missions to update.[/]")
        return None

    index = IntPrompt.ask(
        "[bold cyan]Mission number[/]",
        console=console,
        choices=[str(number) for number in range(1, len(tasks) + 1)],
    )
    return index - 1


def complete_task(console, tasks):
    index = select_task(console, tasks)
    if index is None:
        return

    tasks[index]["done"] = True
    save_tasks(tasks)
    console.print("[green]Mission landed successfully.[/]")


def remove_task(console, tasks):
    index = select_task(console, tasks)
    if index is None:
        return

    removed = tasks.pop(index)
    save_tasks(tasks)
    console.print("Mission aborted:", Text(removed["title"], style="bold"))


def main():
    console = Console()
    tasks = load_tasks()

    while True:
        console.print()
        show_dashboard(console, tasks)

        menu = Table.grid(padding=(0, 2))
        menu.add_column(style="bold cyan")
        menu.add_column()
        menu.add_row("1", "Launch a mission")
        menu.add_row("2", "Refresh flight plan")
        menu.add_row("3", "Complete a mission")
        menu.add_row("4", "Abort a mission")
        menu.add_row("5", "Return to Earth")
        console.print(Panel(menu, title="Command Deck", box=box.ROUNDED))

        choice = Prompt.ask(
            "[bold cyan]Choose a command[/]",
            choices=["1", "2", "3", "4", "5"],
            console=console,
        )
        if choice == "1":
            add_task(console, tasks)
        elif choice == "3":
            complete_task(console, tasks)
        elif choice == "4":
            remove_task(console, tasks)
        elif choice == "5":
            console.print("[bright_blue]Safe travels, Commander.[/]")
            break


if __name__ == "__main__":
    main()
