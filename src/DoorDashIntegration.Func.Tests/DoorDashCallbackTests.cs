using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Moq;
using System.Text.Json;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Func.Serialization;
using DoorDashIntegration.Func.ViewModel.Mappers;
using DoorDashIntegration.Func.ViewModel.Request;
using DoorDashIntegration.Shared.Extensions;
using Xunit;

namespace DoorDashIntegration.Func.Tests
{
    public class DoorDashCallbackTests
    {
        private const string ValidCallBackRequest = "{\r\n  \"event_category\": \"dasher_picked_up\",\r\n  \"delivery\": {\r\n      \"id\": 34290434,\r\n      \"status\": \"picked_up\",\r\n      \"dasher_status\": \"picked_up\",\r\n      \"quoted_delivery_time\": \"2020-07-14T19:57:07Z\",\r\n      \"fee\": 0,\r\n      \"rating\": null,\r\n      \"actual_pickup_time\": \"2020-07-14T20:50:04.918981Z\",\r\n      \"quoted_pickup_time\": \"2020-07-14T19:42:07Z\",\r\n      \"estimated_pickup_time\": \"2020-07-14T23:23:05Z\",\r\n      \"estimated_delivery_time\": \"2020-07-14T23:52:56Z\",\r\n      \"pickup_window_start_time\": \"2020-07-14T23:23:05Z\",\r\n      \"pickup_window_end_time\": \"2020-07-14T23:23:05Z\",\r\n      \"delivery_window_start_time\": \"2020-07-15T20:23:05Z\",\r\n      \"delivery_window_end_time\": \"2020-07-15T23:23:05Z\",\r\n      \"dropoff_address\": {\r\n          \"city\": \"Fremont\",\r\n          \"state\": \"CA\",\r\n          \"street\": \"43514 Christy Street\",\r\n          \"unit\": \"\",\r\n          \"zip_code\": \"94538\",\r\n          \"dasher_parking_details\": \"Parking Stall 1234\"\r\n      },\r\n      \"external_delivery_id\": null,\r\n      \"actual_delivery_time\": \"2020-07-14T20:50:43.380171Z\",\r\n      \"tip\": 0,\r\n      \"signature_required\": false,\r\n      \"signature_image_url\": null,\r\n      \"delivery_tracking_url\": null,\r\n      \"updated_at\": \"2020-07-14T20:49:33.442377Z\",\r\n      \"currency\": \"USD\",\r\n      \"dropoff_instructions\": \"Dropoff instructions\",\r\n      \"pickup_address\": {\r\n          \"city\": \"Palo Alto\",\r\n          \"state\": \"CA\",\r\n          \"street\": \"470 Olive Ave\",\r\n          \"unit\": \"\",\r\n          \"zip_code\": \"\",\r\n          \"dasher_parking_details\": \"Parking Stall 4567\"\r\n      },\r\n      \"dasher\": {\r\n          \"phone_number\": \"+16505555555\",\r\n          \"first_name\": \"Ada\",\r\n          \"last_name\": \"Lovelace\",\r\n          \"id\": 7897789,\r\n          \"profile_image_url\": null,\r\n          \"dasher_phone_number_for_customer\": \"+16505555556\",\r\n          \"vehicle\": {\r\n              \"license_plate_number\": \"PLATENO\",\r\n              \"color\": \"Blue\",\r\n              \"make\": \"Toyota\",\r\n              \"model\": \"Corolla\",\r\n              \"year\": \"2006\"\r\n          },\r\n          \"location\": {\r\n            \"lat\": 123.45,\r\n            \"lng\": -37.91\r\n          }\r\n      },\r\n      \"order_value\": 199,\r\n      \"pickup_instructions\": \"Pickup instructions\",\r\n      \"customer\": {\r\n          \"phone_number\": \"+16505555555\",\r\n          \"first_name\": \"FirtName\",\r\n          \"last_name\": \"LastName\",\r\n          \"email\": \"jtvdev1@gmail.com\"\r\n      }\r\n  },\r\n  \"created_at\": \"2020-07-14T22:11:17.042353Z\",\r\n  \"event_data\": {\r\n  }\r\n}\r\n";


        [Fact]
        public async Task Can_ReadAndDeserialize_Valid_CallbackRequest()
        {
            var request = HttpRequestSetup(null, ValidCallBackRequest);
            var requestBody = await new StreamReader(request.Body).ReadToEndAsync();
            var payload = JsonSerializer.Deserialize<WebhookEventRequest>(requestBody, WebhookSerializerOptions.Default);

            var delivery = payload.Delivery.ToDomain();

            Assert.NotNull(payload);
            Assert.True(payload.EventCategory.GetValueFromDescription<EventCategory>() == EventCategory.DasherPickedUp);
            Assert.True(delivery.DasherStatus == DasherStatus.PickedUp);
        }


        private static HttpRequest HttpRequestSetup(Dictionary<string, StringValues> query, string body)
        {
            var reqMock = new Mock<HttpRequest>();

            reqMock.Setup(req => req.Query).Returns(new QueryCollection(query));
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(body);
            writer.Flush();
            stream.Position = 0;
            reqMock.Setup(req => req.Body).Returns(stream);
            return reqMock.Object;
        }
    }
}
