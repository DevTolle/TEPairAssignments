using System;
using System.Collections.Generic;
using System.Text;
using RestSharp;
using YoMommaJokeGenerator;

namespace YoMommaJokeGenerator.ApiHelper
{
    public class YoMommaAPI
    {
        private readonly string yomommaurl;
        private readonly RestClient client;
        public YoMommaAPI()
        {
            this.yomommaurl = "https://api.yomomma.info/";
            this.client = new RestClient();
        }
        public YoMommaJoke GetJoke()
        {
            RestRequest request = new RestRequest(yomommaurl);
            IRestResponse<YoMommaJoke> response;
            response = client.Get<YoMommaJoke>(request);
            return response.Data;
        }
    }
}
