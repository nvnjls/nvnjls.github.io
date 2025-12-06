using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Minimal reflection-based test runner invoked from the Unity menu.
/// Discovers NUnit tests via Unity's TypeCache and logs results to the Console.
/// </summary>
public static class UnitTestMenu
{
    [MenuItem("Game/UnitTests/Run", priority = 0)]
    public static void RunEditModeTests()
    {
        var sw = Stopwatch.StartNew();
        int passed = 0, failed = 0, total = 0;

        UnityEngine.Debug.Log("Starting EditMode tests (reflection-based)...");

        // Unity caches methods by attribute; this finds all NUnit [Test] methods in loaded assemblies.
        var testMethods = TypeCache.GetMethodsWithAttribute<TestAttribute>();

        foreach (var method in testMethods)
        {
            if (method.IsAbstract || method.IsStatic)
                continue;

            var type = method.DeclaringType;
            if (type == null || type.IsAbstract)
                continue;

            object instance;
            try
            {
                instance = Activator.CreateInstance(type);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError($"Failed to create test fixture {type.FullName}: {e}");
                failed++;
                total++;
                continue;
            }

            var setup = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .FirstOrDefault(m => m.GetCustomAttributes(typeof(SetUpAttribute), inherit: true).Any());
            var teardown = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .FirstOrDefault(m => m.GetCustomAttributes(typeof(TearDownAttribute), inherit: true).Any());

            total++;
            try
            {
                setup?.Invoke(instance, null);
                method.Invoke(instance, null);
                passed++;
                UnityEngine.Debug.Log($"PASSED: {type.Name}.{method.Name}");
            }
            catch (TargetInvocationException ex)
            {
                failed++;
                UnityEngine.Debug.LogError($"FAILED: {type.Name}.{method.Name}\n{ex.InnerException}");
            }
            catch (Exception ex)
            {
                failed++;
                UnityEngine.Debug.LogError($"FAILED: {type.Name}.{method.Name}\n{ex}");
            }
            finally
            {
                try
                {
                    teardown?.Invoke(instance, null);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError($"Teardown failed for {type.Name}.{method.Name}\n{ex}");
                }
            }
        }

        sw.Stop();
        UnityEngine.Debug.Log($"EditMode tests finished. Passed: {passed}, Failed: {failed}, Total: {total}, Duration: {sw.Elapsed.TotalSeconds:F2}s");
    }
}
