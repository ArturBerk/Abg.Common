using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Abg
{
    public static class ThreadingExtensions
    {
        public static async void Forget(this ValueTask task)
        {
            try
            {
                await task;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        
        public static async void Forget(this Task task)
        {
            try
            {
                await task;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        
        public static async void Forget(this Awaitable task)
        {
            try
            {
                await task;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }
}