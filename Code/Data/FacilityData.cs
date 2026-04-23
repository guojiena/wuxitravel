using System.Collections.Generic;
using qimo.Code.Entities;

namespace qimo.Code.Data
{
    /// <summary>
    /// 设施数据存储（仅引用，不重复定义Facility）
    /// </summary>
    public static class FacilityData
    {
        // 休闲娱乐设施
        public static List<Facility> Entertainment => new List<Facility>
    {
        new Facility { Name = "无锡融创乐园", Lat = 31.486, Lng = 120.212, Icon = "fa-gamepad", Color = "#e74c3c", Address = "滨湖区具区路399号" },
        new Facility { Name = "蠡湖公园", Lat = 31.525, Lng = 120.270, Icon = "fa-tree", Color = "#2ecc71", Address = "滨湖区蠡湖大道" },
        new Facility { Name = "太湖之星摩天轮", Lat = 31.522, Lng = 120.268, Icon = "fa-ferris-wheel", Color = "#f39c12", Address = "滨湖区蠡湖公园东侧" },
        new Facility { Name = "无锡博物院", Lat = 31.550, Lng = 120.295, Icon = "fa-university", Color = "#9b59b6", Address = "梁溪区钟书路100号" },
        new Facility { Name = "南长街步行街", Lat = 31.535, Lng = 120.288, Icon = "fa-shopping-bag", Color = "#1abc9c", Address = "梁溪区南长街" },
        new Facility { Name = "无锡动物园", Lat = 31.560, Lng = 120.205, Icon = "fa-paw", Color = "#e67e22", Address = "滨湖区钱荣路98号" },
        new Facility { Name = "融创雪世界", Lat = 31.485, Lng = 120.210, Icon = "fa-snowflake", Color = "#3498db", Address = "滨湖区具区路399号融创文旅城" },
        new Facility { Name = "融创水世界", Lat = 31.484, Lng = 120.211, Icon = "fa-tint", Color = "#18dcff", Address = "滨湖区具区路399号融创文旅城" },
        new Facility { Name = "无锡科技馆", Lat = 31.540, Lng = 120.310, Icon = "fa-microchip", Color = "#74b9ff", Address = "新吴区和风路28号" },
        new Facility { Name = "清明桥古运河景区", Lat = 31.532, Lng = 120.286, Icon = "fa-ship", Color = "#d63031", Address = "梁溪区南长街与永乐路交叉口" }
    };

        // 公共交通设施
        public static List<Facility> Transport => new List<Facility>
    {
        new Facility { Name = "鼋头渚站（公交）", Lat = 31.542, Lng = 120.255, Icon = "fa-bus", Color = "#3498db", Address = "鼋头渚景区入口西侧" },
        new Facility { Name = "惠山古镇站（公交）", Lat = 31.570, Lng = 120.216, Icon = "fa-bus", Color = "#3498db", Address = "惠山古镇主入口北侧" },
        new Facility { Name = "南禅寺站（地铁1号线）", Lat = 31.540, Lng = 120.293, Icon = "fa-subway", Color = "#e67e22", Address = "梁溪区中山路与南长街交叉口" },
        new Facility { Name = "清名桥站（地铁1号线）", Lat = 31.530, Lng = 120.285, Icon = "fa-subway", Color = "#e67e22", Address = "梁溪区清名桥古运河景区北侧" },
        new Facility { Name = "无锡东站（高铁）", Lat = 31.580, Lng = 120.380, Icon = "fa-train", Color = "#d35400", Address = "锡山区翠山路" },
        new Facility { Name = "无锡站（普铁/高铁）", Lat = 31.555, Lng = 120.298, Icon = "fa-train", Color = "#d35400", Address = "梁溪区车站路1号" },
        new Facility { Name = "蠡湖大道站（公交）", Lat = 31.520, Lng = 120.265, Icon = "fa-bus", Color = "#3498db", Address = "蠡湖公园南侧" },
        new Facility { Name = "融创文旅城站（公交）", Lat = 31.483, Lng = 120.213, Icon = "fa-bus", Color = "#3498db", Address = "融创文旅城入口处" },
        new Facility { Name = "东林广场站（地铁2号线）", Lat = 31.560, Lng = 120.300, Icon = "fa-subway", Color = "#27ae60", Address = "梁溪区人民东路与解放东路交叉口" },
        new Facility { Name = "无锡硕放机场", Lat = 31.500, Lng = 120.385, Icon = "fa-plane", Color = "#9b59b6", Address = "新吴区空港二路" }
    };

        // 餐饮设施
        public static List<Facility> Food => new List<Facility>
    {
        new Facility { Name = "三凤桥酱排骨（总店）", Lat = 31.548, Lng = 120.290, Icon = "fa-utensils", Color = "#c0392b", Address = "梁溪区中山路240号", Type = "无锡菜/老字号" },
        new Facility { Name = "无锡小笼包专卖店", Lat = 31.545, Lng = 120.292, Icon = "fa-birthday-cake", Color = "#f1c40f", Address = "梁溪区南长街120号", Type = "无锡小吃" },
        new Facility { Name = "外婆家（无锡八佰伴店）", Lat = 31.552, Lng = 120.300, Icon = "fa-utensils", Color = "#27ae60", Address = "梁溪区中山路168号八佰伴7楼", Type = "浙菜/家常菜" },
        new Facility { Name = "星巴克（南长街店）", Lat = 31.536, Lng = 120.287, Icon = "fa-coffee", Color = "#8e44ad", Address = "梁溪区南长街150号", Type = "咖啡/甜点" },
        new Facility { Name = "无锡本帮菜餐厅（梅里古镇店）", Lat = 31.543, Lng = 120.282, Icon = "fa-utensils", Color = "#16a085", Address = "新吴区梅里古镇18号", Type = "无锡菜" },
        new Facility { Name = "海底捞火锅（融创茂店）", Lat = 31.485, Lng = 120.212, Icon = "fa-hotdog", Color = "#e74c3c", Address = "滨湖区具区路399号融创茂4楼", Type = "火锅" },
        new Facility { Name = "小龙坎火锅（南禅寺店）", Lat = 31.541, Lng = 120.294, Icon = "fa-hotdog", Color = "#d35400", Address = "梁溪区南禅寺步行街18号", Type = "川味火锅" },
        new Facility { Name = "穆桂英美食（南长街店）", Lat = 31.538, Lng = 120.289, Icon = "fa-bowl-rice", Color = "#f39c12", Address = "梁溪区南长街200号", Type = "无锡小吃/点心" },
        new Facility { Name = "喜茶（无锡八佰伴店）", Lat = 31.551, Lng = 120.299, Icon = "fa-wine-glass", Color = "#ff3838", Address = "梁溪区中山路168号八佰伴1楼", Type = "奶茶/甜点" },
        new Facility { Name = "老无锡菜馆（惠山古镇店）", Lat = 31.571, Lng = 120.217, Icon = "fa-utensils", Color = "#2c3e50", Address = "滨湖区惠山古镇10号", Type = "无锡菜/家常菜" },
        new Facility { Name = "KFC（鼋头渚店）", Lat = 31.543, Lng = 120.256, Icon = "fa-hamburger", Color = "#ffc107", Address = "鼋头渚景区入口东侧", Type = "快餐" },
        new Facility { Name = "必胜客（融创茂店）", Lat = 31.484, Lng = 120.211, Icon = "fa-pizza-slice", Color = "#e67e22", Address = "滨湖区具区路399号融创茂1楼", Type = "披萨/西餐" },
        new Facility { Name = "无锡馄饨店（清明桥店）", Lat = 31.533, Lng = 120.287, Icon = "fa-bowl-food", Color = "#95a5a6", Address = "梁溪区清明桥古运河景区内", Type = "无锡小吃" },
        new Facility { Name = "泰国菜餐厅（万象城店）", Lat = 31.530, Lng = 120.315, Icon = "fa-lemon", Color = "#2ecc71", Address = "滨湖区金石路88号万象城3楼", Type = "泰国菜" }
    };

        // 便民服务设施
        public static List<Facility> Convenience => new List<Facility>
    {
        new Facility { Name = "华润万家超市（南禅寺店）", Lat = 31.542, Lng = 120.295, Icon = "fa-store", Color = "#2c3e50", Address = "梁溪区南禅寺步行街30号" },
        new Facility { Name = "海王星辰药店（中山路店）", Lat = 31.547, Lng = 120.288, Icon = "fa-pills", Color = "#e74c3c", Address = "梁溪区中山路220号" },
        new Facility { Name = "工商银行（无锡分行）", Lat = 31.550, Lng = 120.298, Icon = "fa-university", Color = "#3498db", Address = "梁溪区中山路258号" },
        new Facility { Name = "菜鸟驿站（惠山古镇店）", Lat = 31.571, Lng = 120.215, Icon = "fa-box", Color = "#f39c12", Address = "滨湖区惠山古镇25号" },
        new Facility { Name = "公共厕所（鼋头渚景区内）", Lat = 31.544, Lng = 120.258, Icon = "fa-restroom", Color = "#95a5a6", Address = "鼋头渚景区核心区" },
        new Facility { Name = "顺丰速运（南长街网点）", Lat = 31.537, Lng = 120.286, Icon = "fa-truck", Color = "#d35400", Address = "梁溪区南长街180号" },
        new Facility { Name = "中国移动营业厅（中山路店）", Lat = 31.549, Lng = 120.292, Icon = "fa-mobile-alt", Color = "#27ae60", Address = "梁溪区中山路230号" },
        new Facility { Name = "加油站（蠡湖大道站）", Lat = 31.518, Lng = 120.263, Icon = "fa-gas-pump", Color = "#e74c3c", Address = "滨湖区蠡湖大道与具区路交叉口" },
        new Facility { Name = "全家便利店（融创文旅城店）", Lat = 31.483, Lng = 120.214, Icon = "fa-store", Color = "#3498db", Address = "滨湖区具区路399号融创文旅城入口" },
        new Facility { Name = "无锡图书馆", Lat = 31.545, Lng = 120.305, Icon = "fa-book", Color = "#9b59b6", Address = "滨湖区钟书路1号" }
    };

        // 酒店设施
        public static List<Facility> Hotel => new List<Facility>
    {
        new Facility { Name = "无锡君来洲际酒店", Lat = 31.540, Lng = 120.300, Icon = "fa-hotel", Color = "#1abc9c", Address = "梁溪区永和路6号", Level = "五星级" },
        new Facility { Name = "无锡融创万达文华酒店", Lat = 31.482, Lng = 120.208, Icon = "fa-hotel", Color = "#9b59b6", Address = "滨湖区具区路399号", Level = "五星级" },
        new Facility { Name = "维也纳酒店（南禅寺店）", Lat = 31.542, Lng = 120.296, Icon = "fa-bed", Color = "#3498db", Address = "梁溪区南禅寺步行街25号", Level = "四星级" },
        new Facility { Name = "如家酒店（中山路店）", Lat = 31.550, Lng = 120.293, Icon = "fa-bed", Color = "#e67e22", Address = "梁溪区中山路260号", Level = "快捷酒店" },
        new Facility { Name = "汉庭酒店（惠山古镇店）", Lat = 31.572, Lng = 120.218, Icon = "fa-bed", Color = "#f39c12", Address = "滨湖区惠山古镇30号", Level = "快捷酒店" },
        new Facility { Name = "无锡南长街民宿", Lat = 31.536, Lng = 120.285, Icon = "fa-home", Color = "#2ecc71", Address = "梁溪区南长街160号", Level = "特色民宿" },
        new Facility { Name = "无锡太湖饭店", Lat = 31.525, Lng = 120.250, Icon = "fa-hotel", Color = "#16a085", Address = "滨湖区环湖路1号", Level = "四星级" },
        new Facility { Name = "全季酒店（无锡东站店）", Lat = 31.581, Lng = 120.378, Icon = "fa-bed", Color = "#2c3e50", Address = "锡山区翠山路8号", Level = "中档酒店" },
        new Facility { Name = "无锡古运河民宿", Lat = 31.533, Lng = 120.288, Icon = "fa-home", Color = "#d63031", Address = "梁溪区清明桥古运河景区内", Level = "网红民宿" },
        new Facility { Name = "希尔顿欢朋酒店（无锡新区店）", Lat = 31.540, Lng = 120.340, Icon = "fa-hotel", Color = "#74b9ff", Address = "新吴区长江北路100号", Level = "四星级" }
    };

        // 所有设施分组
        public static Dictionary<string, List<Facility>> AllFacilities => new Dictionary<string, List<Facility>>
    {
        { "entertainment", Entertainment },
        { "transport", Transport },
        { "food", Food },
        { "convenience", Convenience },
        { "hotel", Hotel }
    };
    }
}