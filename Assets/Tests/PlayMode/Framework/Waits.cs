using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;

namespace Purrventure.Tests
{
    public static class Waits
    {
        /// <summary>
        /// Checks the condition once per frame until it is true.
        /// Fails the test if it is still false after timeout seconds (game time).
        /// </summary>
        public static IEnumerator Until(Func<bool> condition, float timeout, string failMessage)
        {
            float end = Time.time + timeout;
            while (!condition())
            {
                if (Time.time > end)
                {
                    Assert.Fail($"{failMessage} (waited {timeout} s)");
                }
                yield return null;
            }
        }
    }
}
