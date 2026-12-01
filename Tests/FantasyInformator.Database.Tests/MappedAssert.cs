using System.Collections;
using System.Reflection;
using FantasyInformator.Database.Models;

namespace FantasyInformator.Database.Tests;

/// <summary>
/// Checks by reflection that a model holds the values of the database model it was mapped from, so a field a mapper
/// forgets makes the test fail.
/// </summary>
public static class MappedAssert
{
    private static readonly string[] DatabaseOnlyFields =
    [
        nameof(BaseEntityDb.Id),
        nameof(BaseEntityDb.CreatedUtc),
        nameof(BaseEntityDb.UpdatedUtc),
    ];

    /// <summary>
    /// Checks the own fields of <paramref name="model"/>, and of each child in its lists, against
    /// <paramref name="databaseModel"/>.
    /// </summary>
    public static void Equal(object databaseModel, object model)
    {
        OwnFieldsEqual(databaseModel, model);

        foreach (var childList in SourceFactory.GetChildLists(databaseModel.GetType()))
        {
            var databaseChildren = (IList)childList.GetValue(databaseModel)!;
            var children = (IList)model.GetType().GetProperty(childList.Name)!.GetValue(model)!;

            Assert.HasCount(databaseChildren.Count, children, $"Number of elements in {childList.Name}");

            for (var elementNumber = 0; elementNumber < databaseChildren.Count; elementNumber++)
            {
                OwnFieldsEqual(databaseChildren[elementNumber]!, children[elementNumber]!);
            }
        }
    }

    /// <summary>
    /// Checks that <paramref name="model"/> has each own field of <paramref name="databaseModel"/>, except
    /// <see cref="DatabaseOnlyFields"/>, with the same value, comparing enums by name.
    /// </summary>
    public static void OwnFieldsEqual(object databaseModel, object model)
    {
        List<PropertyInfo> databaseFields =
        [
            .. SourceFactory.GetOwnFields(databaseModel.GetType()).Where(x => !DatabaseOnlyFields.Contains(x.Name)),
        ];
        Assert.IsNotEmpty(databaseFields);

        foreach (var databaseField in databaseFields)
        {
            var field = model.GetType().GetProperty(databaseField.Name);
            Assert.IsNotNull(field, $"{databaseField.Name} exists in the model");

            var databaseValue = databaseField.GetValue(databaseModel);
            var value = field.GetValue(model);

            if (databaseField.PropertyType.IsEnum)
            {
                Assert.AreEqual(databaseValue!.ToString(), value!.ToString(), databaseField.Name);
            }
            else
            {
                Assert.AreEqual(databaseValue, value, databaseField.Name);
            }
        }
    }
}
