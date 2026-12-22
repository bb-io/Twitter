using System.Net;
using Apps.Twitter.Constants;
using Apps.Twitter.Dto;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Utils.RestSharp;
using Newtonsoft.Json;
using RestSharp;

namespace Apps.Twitter.Api;

public class TwitterRestClient() : BlackBirdRestClient(new RestClientOptions { BaseUrl = new(UrlConstants.TwitterApiUrl) })
{
    protected override JsonSerializerSettings JsonSettings => JsonConfig.JsonSettings;

    protected override Exception ConfigureErrorException(RestResponse response)
    {
        if(response.StatusCode == HttpStatusCode.TooManyRequests)
            return new PluginApplicationException("You've exceeded your requests limit. Please wait approximately 15 min to continue");

        try
        {
            var error = JsonConvert.DeserializeObject<ErrorDto>(response.Content!)!;
            return new PluginApplicationException(error.ToString());
        }
        catch (Exception e)
        {
            return new PluginApplicationException($"Status code: {response.StatusCode}, Content: {response.Content}");
        }
    }
}