using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Keeps every component findable: in a group of the EGTK Add Component menu (or hidden on
/// purpose with an empty path), and with a ? button that opens a real place on the docs site.
/// </summary>
public class ComponentAttributeTests
{
    private const string Docs = "https://caseyfarina.github.io/egtk-docs/";

    private static IEnumerable<Type> Components()
    {
        return typeof(GameHealthManager).Assembly.GetTypes()
            .Where(t => t.IsPublic && !t.IsAbstract && typeof(MonoBehaviour).IsAssignableFrom(t))
            .OrderBy(t => t.Name);
    }

    [Test]
    public void EveryComponent_IsInTheEgtkMenuOrHidden([ValueSource(nameof(Components))] Type type)
    {
        var menu = (AddComponentMenu)Attribute.GetCustomAttribute(type, typeof(AddComponentMenu), false);
        Assert.IsNotNull(menu, $"{type.Name} needs [AddComponentMenu]");
        Assert.IsTrue(menu.componentMenu == "" || menu.componentMenu.StartsWith("EGTK/"),
            $"{type.Name} is at '{menu.componentMenu}', outside the EGTK menu");
    }

    [Test]
    public void EveryComponent_HelpButtonOpensASpecificPage([ValueSource(nameof(Components))] Type type)
    {
        var help = (HelpURLAttribute)Attribute.GetCustomAttribute(type, typeof(HelpURLAttribute), false);
        Assert.IsNotNull(help, $"{type.Name} needs [HelpURL]");
        Assert.IsTrue(help.URL.StartsWith(Docs) && help.URL.Length > Docs.Length,
            $"{type.Name} links to '{help.URL}', not to a page or catalog row");
    }
}
