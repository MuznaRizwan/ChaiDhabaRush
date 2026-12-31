using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The level files load, and missing numbers are reported by name.
/// No test here knows a level's own numbers, so rebalancing a level never breaks one.
/// </summary>
public class LevelLoadingTests
{
    private const string LevelListPath = "Assets/Data/LevelList.asset";
    private const string RegularPath = "Assets/Data/Customers/Regular.asset";
    private const string FirstLevelPath = "Assets/Data/Levels/Level1.asset";

    [Test]
    public void GameHasAtLeastTenDifferentLevels()
    {
        LevelListData list = Load<LevelListData>(LevelListPath);

        CollectionAssert.IsEmpty(list.Problems());
        Assert.GreaterOrEqual(list.levels.Length, 10);
        CollectionAssert.AllItemsAreUnique(list.levels);
    }

    [Test]
    public void EveryLevelIsReadyToPlay()
    {
        foreach (LevelData level in Load<LevelListData>(LevelListPath).levels)
        {
            CollectionAssert.IsEmpty(level.Problems(), level.name);
        }
    }

    [Test]
    public void EmptyRowInTheLevelListIsReported()
    {
        LevelListData list = CopyOf<LevelListData>(LevelListPath, "TestList");
        list.levels[1] = null;

        CollectionAssert.AreEqual(new[] { "TestList: row 2 of Levels is empty." }, list.Problems());

        Object.DestroyImmediate(list);
    }

    [Test]
    public void CustomerTypeWithNoPatienceIsReportedByName()
    {
        CustomerTypeData type = CopyOf<CustomerTypeData>(RegularPath, "TestCustomer");
        LevelData level = CopyOf<LevelData>(FirstLevelPath, "TestLevel");
        level.customers = new[] { new CustomerShare { type = type, share = 1 } };
        CollectionAssert.IsEmpty(level.Problems());

        type.patienceMultiplier = 0f;

        // The level passes it on, and the game does not start a level that has problems.
        CollectionAssert.AreEqual(new[] { "TestCustomer: Patience Multiplier must be above 0." }, level.Problems());

        Object.DestroyImmediate(type);
        Object.DestroyImmediate(level);
    }

    [Test]
    public void LevelWithNoPatienceIsReportedByName()
    {
        LevelData level = CopyOf<LevelData>(FirstLevelPath, "TestLevel");
        level.patienceSeconds = 0f;

        CollectionAssert.AreEqual(new[] { "TestLevel: Patience Seconds must be above 0." }, level.Problems());

        Object.DestroyImmediate(level);
    }

    [Test]
    public void NewLevelWithNothingFilledInIsReported()
    {
        LevelData level = ScriptableObject.CreateInstance<LevelData>();
        level.name = "NewLevel";

        string[] problems = level.Problems().ToArray();

        CollectionAssert.Contains(problems, "NewLevel: Money Target must be above 0.");
        CollectionAssert.Contains(problems, "NewLevel: the Menu is empty.");
        CollectionAssert.Contains(problems, "NewLevel: the Customers list is empty.");

        Object.DestroyImmediate(level);
    }

    private static T Load<T>(string path) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        Assert.IsNotNull(asset, $"{path} is missing.");
        return asset;
    }

    /// <summary>A copy in memory, so a test never changes the real file.</summary>
    private static T CopyOf<T>(string path, string name) where T : ScriptableObject
    {
        T copy = Object.Instantiate(Load<T>(path));
        copy.name = name;
        return copy;
    }
}
