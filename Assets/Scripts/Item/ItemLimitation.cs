using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemLimitation : MonoBehaviour
{
    [Serializable]
    public class ItemLimitationDefinition
    {
        public ItemData item;
        public int limitedCount;
    }

    public class ItemLimitationTrack
    {
        public ItemLimitationDefinition limitDefinition;
        public int currentLimitation;
    }

    [SerializeField] private List<ItemLimitationDefinition> limitationDatabase = new();


    private List<ItemLimitationTrack> currentLimitItems = new();
    public static ItemLimitation Instance { get; private set; }

    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        foreach (var limitRecord in limitationDatabase)
        {
            ItemLimitationTrack limitTrack = new()
            {
                limitDefinition = limitRecord,
                currentLimitation = 0,
            };

            currentLimitItems.Add(limitTrack);
        }
    }

    public bool IsInLimit(ItemData itemData)
    {
        if (FindItemInDatabase(itemData, out ItemLimitationDefinition limitRecord, out ItemLimitationTrack limitTrack))
        {
            return limitTrack.currentLimitation > limitRecord.limitedCount;
        }

        return false;
    }

    public void IncreaseItemCount(ItemData itemData)
    {
        if (FindItemInDatabase(itemData, out _, out ItemLimitationTrack limitTrack))
        {
            limitTrack.currentLimitation++;
        }
    }

    private bool FindItemInDatabase(ItemData itemData, out ItemLimitationDefinition limitRecord, out ItemLimitationTrack limitTrack)
    {
        limitRecord = null;
        limitTrack = null;

        limitRecord = limitationDatabase.FirstOrDefault(l => l.item == itemData);
        if (limitRecord == null) return false;

        var limitRecordToFind = limitRecord;
        limitTrack = currentLimitItems.FirstOrDefault(l => l.limitDefinition == limitRecordToFind);
        if (limitTrack == null)
        {
            ItemLimitationTrack newLimitTrack = new()
            {
                limitDefinition = limitRecord,
                currentLimitation = 0,
            };
            currentLimitItems.Add(newLimitTrack);
            limitTrack = newLimitTrack;
        }

        return true;
    }
}