#!/usr/bin/env python3

import json
from pathlib import Path


BANNER = """
  *  .       *       .      *
      SPACE MISSION CONTROL
  .       *       .       *       .
"""
TODO_FILE = Path("todos.json")


def load_tasks():
    if not TODO_FILE.exists():
        return []

    with TODO_FILE.open("r", encoding="utf-8") as file:
        tasks = json.load(file)
    return tasks


def save_tasks(tasks):
    with TODO_FILE.open("w", encoding="utf-8") as file:
        json.dump(tasks, file, indent=2)


def list_tasks(tasks):
    if not tasks:
        print("No missions on the flight plan.")
        return

    for index, task in enumerate(tasks, start=1):
        status = "landed" if task["done"] else "in flight"
        print(f"{index}. [{status}] {task['title']}")


def add_task(tasks):
    title = input("Mission: ").strip()
    if title:
        tasks.append({"title": title, "done": False})
        save_tasks(tasks)
        print("Mission added to the flight plan.")


def complete_task(tasks):
    list_tasks(tasks)
    if not tasks:
        return

    try:
        index = int(input("Mission number: ")) - 1
        if 0 <= index < len(tasks):
            tasks[index]["done"] = True
            save_tasks(tasks)
            print("Mission landed successfully.")
        else:
            print("Invalid mission number.")
    except ValueError:
        print("Please enter a number.")


def remove_task(tasks):
    list_tasks(tasks)
    if not tasks:
        return

    try:
        index = int(input("Mission number: ")) - 1
        if 0 <= index < len(tasks):
            removed = tasks.pop(index)
            save_tasks(tasks)
            print(f"Mission aborted: {removed['title']}")
        else:
            print("Invalid mission number.")
    except ValueError:
        print("Please enter a number.")


def main():
    tasks = load_tasks()

    while True:
        print(BANNER)
        print("1. Launch a mission")
        print("2. View flight plan")
        print("3. Complete a mission")
        print("4. Abort a mission")
        print("5. Return to Earth")

        choice = input("Choose: ").strip()
        if choice == "1":
            add_task(tasks)
        elif choice == "2":
            list_tasks(tasks)
        elif choice == "3":
            complete_task(tasks)
        elif choice == "4":
            remove_task(tasks)
        elif choice == "5":
            break
        else:
            print("Invalid choice.")


if __name__ == "__main__":
    main()
