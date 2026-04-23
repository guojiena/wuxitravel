using System.Collections.Generic;
using qimo.Code.Entities;

namespace qimo.Code.Data
{
    /// <summary>
    /// 景区数据存储（仅引用，不重复定义Scenic）
    /// </summary>
    public static class ScenicData
    {
        public static List<Scenic> GetAllScenics()
        {
            return new List<Scenic>
        {
            new Scenic { Name = "鼋头渚", Lng = 120.259, Lat = 31.544 },
            new Scenic { Name = "惠山古镇", Lng = 120.214, Lat = 31.572 },
            new Scenic { Name = "蠡园", Lng = 120.263, Lat = 31.528 },
            new Scenic { Name = "南禅寺", Lng = 120.291, Lat = 31.541 },
            new Scenic { Name = "清名桥古运河景区", Lng = 120.286, Lat = 31.532 },
            new Scenic { Name = "梅园", Lng = 120.178, Lat = 31.565 },
            new Scenic { Name = "无锡融创文旅城", Lng = 120.211, Lat = 31.485 },
            new Scenic { Name = "荡口古镇", Lng = 120.453, Lat = 31.547 },
            new Scenic { Name = "太湖之星摩天轮", Lng = 120.268, Lat = 31.522 },
            new Scenic { Name = "鹅湖玫瑰园", Lng = 120.442, Lat = 31.551 },
            new Scenic { Name = "寄畅园", Lng = 120.217, Lat = 31.569 },
            new Scenic { Name = "东林书院", Lng = 120.295, Lat = 31.558 },
            new Scenic { Name = "三国城", Lng = 120.242, Lat = 31.498 },
            new Scenic { Name = "水浒城", Lng = 120.245, Lat = 31.496 }
        };
        }
    }
}