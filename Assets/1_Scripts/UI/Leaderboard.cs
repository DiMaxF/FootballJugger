using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class Leaderboard : ViewController
{
    [Header("Settings")]
    [SerializeField] private List<string> names;
    [SerializeField, Range(1, 50)] private int userCount = 10;
    [SerializeField] private int minScore = 0;
    [SerializeField] private int maxScore = 100;

    [Header("Leaderboard")]
    private Dictionary<string, int> leaderboard = new Dictionary<string, int>();
    private DateTime lastResetDate;
    private TimeSpan resetInterval = new TimeSpan(1, 0, 0, 0);

    public string DeviceUserName
    {
        get => PlayerPrefs.GetString("username", "YOU");
        set => PlayerPrefs.SetString("username", value);
    }

    private void OnEnable()
    {
        LoadLeaderboard();
        UpdateUI();

    }

    private void UpdateUI()
    {
        var sortedLeaderboard = leaderboard.OrderByDescending(entry => entry.Value).ToList();
        var list = new List<LeaderboardViewData>();
        var c = 0;
        foreach (var el in sortedLeaderboard)
        {
            c++;
            list.Add(new LeaderboardViewData(el.Key == DeviceUserName ? el.Value : el.Value, c, el.Key));
        }
        UpdateViews(list);
    }

    private void LoadResetDate()
    {
        if (PlayerPrefs.HasKey("LastResetDate"))
        {
            lastResetDate = DateTime.Parse(PlayerPrefs.GetString("LastResetDate"));
        }
        else
        {
            lastResetDate = DateTime.Now;
            PlayerPrefs.SetString("LastResetDate", lastResetDate.ToString());
            PlayerPrefs.Save();
        }
    }


    private TimeSpan GetNextResetInterval(TimeSpan timeSinceLastReset)
    {
        long elapsedIntervals = (long)(timeSinceLastReset.Ticks / resetInterval.Ticks);
        return TimeSpan.FromTicks(resetInterval.Ticks * (elapsedIntervals + 1));

    }

    private void Start()
    {
        StartCoroutine(ManageLeaderboardRoutine());
    }
    private IEnumerator ManageLeaderboardRoutine()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(1.5f);

            LoadResetDate();

            TimeSpan timeSinceLastReset = DateTime.Now - lastResetDate;
            if (timeSinceLastReset >= resetInterval)
            {
                ResetLeaderboard();
            }

            UpdateUI();
        }
    }
    private void ResetLeaderboard()
    {
        leaderboard.Clear();
        leaderboard[DeviceUserName] = gameData.record;

        HashSet<string> usedNames = new HashSet<string> { DeviceUserName };

        for (int i = 0; i < userCount; i++)
        {
            string randomName;
            int attempts = 0;
            const int maxAttempts = 100;

            do
            {
                randomName = names[UnityEngine.Random.Range(0, names.Count)];
                attempts++;
                if (attempts > maxAttempts) break;
            } while (usedNames.Contains(randomName));

            if (attempts <= maxAttempts)
            {
                usedNames.Add(randomName);
                leaderboard[randomName] = UnityEngine.Random.Range(minScore, maxScore);
            }
        }


        SaveLeaderboard();
        lastResetDate = DateTime.Now;
        PlayerPrefs.SetString("LastResetDate", lastResetDate.ToString());
        PlayerPrefs.Save();
    }


    private void SaveLeaderboard()
    {
        string json = JsonUtility.ToJson(new SerializableLeaderboard(leaderboard));
        PlayerPrefs.SetString("LeaderboardData", json);
        PlayerPrefs.Save();
    }

    private void LoadLeaderboard()
    {
        leaderboard.Clear();
        if (PlayerPrefs.HasKey("LeaderboardData"))
        {
            string json = PlayerPrefs.GetString("LeaderboardData");
            var data = JsonUtility.FromJson<SerializableLeaderboard>(json);
            if (data != null)
            {
                leaderboard = data.ToDictionary();
            }
        }

        TimeSpan timeSinceLastReset = DateTime.Now - lastResetDate;
        if (timeSinceLastReset >= resetInterval)
        {
            ResetLeaderboard();
        }
        leaderboard[DeviceUserName] = gameData.record;
    }

    public override void ExtraInit<TView, TData>(TView view, TData data){
        var sortedLeaderboard = leaderboard.OrderByDescending(entry => entry.Value).ToList();
    }

    [Serializable]
    private class SerializableLeaderboard
    {
        public List<string> keys;
        public List<int> values;

        public SerializableLeaderboard(Dictionary<string, int> dict)
        {
            keys = dict.Keys.ToList();
            values = dict.Values.ToList();
        }

        public Dictionary<string, int> ToDictionary()
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();
            for (int i = 0; i < keys.Count; i++)
            {
                dict[keys[i]] = values[i];
            }
            return dict;
        }
    }
}

public class LeaderboardViewData
{
    public int value;
    public int count;
    public string username;
    public LeaderboardViewData(int v, int c, string u)
    {
        value = v;
        count = c;
        username = u;
    }
}