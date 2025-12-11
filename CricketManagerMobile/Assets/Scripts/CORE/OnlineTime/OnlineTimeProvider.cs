using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace CORE.OnlineTime
{
    public class OnlineTimeProvider
    {

        private const string TimeApiUrl = "http://worldtimeapi.org/api/timezone/Etc/UTC";

        public async Task<DateTime?> GetOnlineTimeAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(TimeApiUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = await response.Content.ReadAsStringAsync();
                        OnlineTimeResponse timeResponse = JsonUtility.FromJson<OnlineTimeResponse>(jsonResponse);
                        return DateTime.Parse(timeResponse.datetime);
                    }
                    else
                    {
                        Debug.LogError($"Error fetching online time: {response.ReasonPhrase}");
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Exception occurred while fetching online time: {ex.Message}");
                    return null;
                }
            }
        }

        [Serializable]
        private class OnlineTimeResponse
        {
            public string datetime;
        }

        private DateTime NetworkTime;
    }
}
