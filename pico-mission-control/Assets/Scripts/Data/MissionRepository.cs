using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MissionControl.Data
{
    /// <summary>
    /// Loads, edits and persists the flight plan as JSON on the headset.
    /// </summary>
    public class MissionRepository
    {
        public const int MaxTitleLength = 80;

        [Serializable]
        private class MissionList
        {
            public List<MissionTask> missions = new();
        }

        private readonly string filePath;
        private readonly List<MissionTask> missions = new();

        /// <summary>Raised whenever the mission list is loaded or modified.</summary>
        public event Action Changed;

        public IReadOnlyList<MissionTask> Missions => missions;
        public string FilePath => filePath;

        public MissionRepository(string filePath)
        {
            this.filePath = filePath;
        }

        public static MissionRepository CreateDefault()
        {
            return new MissionRepository(Path.Combine(Application.persistentDataPath, "missions.json"));
        }

        public void Load()
        {
            missions.Clear();

            if (File.Exists(filePath))
            {
                try
                {
                    var data = JsonUtility.FromJson<MissionList>(File.ReadAllText(filePath));
                    if (data?.missions != null)
                    {
                        foreach (var mission in data.missions)
                        {
                            if (mission != null && !string.IsNullOrWhiteSpace(mission.title))
                            {
                                missions.Add(mission);
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogWarning($"[MissionControl] Could not read {filePath}: {exception.Message}");
                }
            }

            Changed?.Invoke();
        }

        public bool Add(string title)
        {
            title = title?.Trim();
            if (string.IsNullOrEmpty(title))
            {
                return false;
            }

            if (title.Length > MaxTitleLength)
            {
                title = title.Substring(0, MaxTitleLength);
            }

            missions.Add(new MissionTask(title));
            SaveAndNotify();
            return true;
        }

        public bool Complete(int index)
        {
            if (!IsValidIndex(index) || missions[index].done)
            {
                return false;
            }

            missions[index].done = true;
            SaveAndNotify();
            return true;
        }

        public bool Remove(int index)
        {
            if (!IsValidIndex(index))
            {
                return false;
            }

            missions.RemoveAt(index);
            SaveAndNotify();
            return true;
        }

        private bool IsValidIndex(int index) => index >= 0 && index < missions.Count;

        private void SaveAndNotify()
        {
            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonUtility.ToJson(new MissionList { missions = missions }, true);
                File.WriteAllText(filePath, json);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[MissionControl] Could not save {filePath}: {exception.Message}");
            }

            Changed?.Invoke();
        }
    }
}
