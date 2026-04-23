using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using qimo.Code.Entities;
using qimo.Code.Data;
using qimo.Code.Helpers;

namespace qimo
{
    public class ScenicFacilityHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            // 处理预检请求（OPTIONS）
            if (context.Request.HttpMethod == "OPTIONS")
            {
                context.Response.StatusCode = 200;
                context.Response.End();
                return;
            }
            // 设置响应格式（UTF-8编码，避免中文乱码）
            context.Response.ContentType = "application/json;charset=utf-8";
            context.Response.Charset = "utf-8";

            try
            {
                // 1. 获取前端参数
                string scenicName = context.Request.QueryString["name"];
                scenicName = HttpUtility.UrlDecode(scenicName); // 解码中文参数
                double radius = 3;
                if (!string.IsNullOrWhiteSpace(context.Request.QueryString["radius"]))
                {
                    double.TryParse(context.Request.QueryString["radius"], out radius);
                }

                // 2. 参数校验
                if (string.IsNullOrEmpty(scenicName))
                {
                    WriteResponse(context, 400, "请传入景区名称（参数名：name）");
                    return;
                }

                // 3. 调用Data类获取景区信息（使用你已有的ScenicData）
                Scenic targetScenic = null;
                foreach (var scenic in ScenicData.GetAllScenics())
                {
                    // 严格匹配名称（确保前后端名称一致）
                    if (scenic.Name == scenicName)
                    {
                        targetScenic = scenic;
                        break;
                    }
                }
                if (targetScenic == null)
                {
                    WriteResponse(context, 404, $"未找到景区：{scenicName}");
                    return;
                }

                // 4. 调用Data类获取设施+过滤（使用已有的FacilityData）
                Dictionary<string, List<Facility>> filteredFacilities = new Dictionary<string, List<Facility>>();
                foreach (var kvp in FacilityData.AllFacilities)
                {
                    var nearbyFacilities = new List<Facility>();
                    foreach (var fac in kvp.Value)
                    {
                        // 调用DistanceHelper计算距离（使用你已有的工具类）
                        var distance = DistanceHelper.CalculateDistance(
                            targetScenic.Lat, targetScenic.Lng,
                            fac.Lat, fac.Lng
                        );
                        if (distance <= radius)
                        {
                            nearbyFacilities.Add(fac);
                        }
                    }
                    filteredFacilities.Add(kvp.Key, nearbyFacilities);
                }

                // 5. 调用Data类获取地铁+过滤（使用已有的SubwayLineData）
                List<object> filteredSubways = new List<object>();
                foreach (var line in SubwayLineData.GetAllSubwayLines())
                {
                    // 调用DistanceHelper判断地铁是否在范围内
                    if (DistanceHelper.IsLineInRadius(line, targetScenic.Lat, targetScenic.Lng, radius))
                    {
                        // 转换地铁坐标格式（适配前端Leaflet）
                        var points = new List<double[]>();
                        foreach (var p in line.Points)
                        {
                            points.Add(new double[] { p.Lat, p.Lng });
                        }
                        filteredSubways.Add(new
                        {
                            Name = line.Name,
                            Color = line.Color,
                            Points = points
                        });
                    }
                }

                // 6. 返回结果（与前端数据结构匹配）
                WriteResponse(context, 200, "查询成功", new
                {
                    scenicInfo = targetScenic,
                    facilities = filteredFacilities,
                    subwayLines = filteredSubways
                });
            }
            catch (Exception ex)
            {
                // 捕获异常并返回错误
                WriteResponse(context, 500, $"服务器错误：{ex.Message}");
            }
        }

        /// <summary>
        /// 统一响应写入（封装JSON序列化）
        /// </summary>
        private void WriteResponse(HttpContext context, int code, string msg, object data = null)
        {
            var response = new
            {
                code = code,
                msg = msg,
                data = data
            };
            // 序列化配置（处理循环引用）
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };
            context.Response.Write(JsonConvert.SerializeObject(response, settings));
        }

        public bool IsReusable => false;
    }
}