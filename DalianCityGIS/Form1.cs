using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.DataSourcesFile;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geoprocessor;
using ESRI.ArcGIS.AnalysisTools;
using ESRI.ArcGIS.Geoprocessing;
using MessageBox = System.Windows.Forms.MessageBox;
using System.IO;
using Buffer = ESRI.ArcGIS.AnalysisTools.Buffer;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.ADF;
using ESRI.ArcGIS.ADF.BaseClasses;
using ESRI.ArcGIS.ADF.CATIDs;
using ESRI.ArcGIS.DataSourcesGDB;
using ESRI.ArcGIS.Output;
using ESRI.ArcGIS.SystemUI;
using ESRI.ArcGIS.GeoAnalyst;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.SpatialAnalyst;
using System.Configuration;
using ESRI.ArcGIS.NetworkAnalyst;
using Sunny.UI;
using System.Collections;
using Newtonsoft.Json;
using System.Text.Json;
using ESRI.ArcGIS.Analyst3DTools;
using ESRI.ArcGIS.DataManagementTools;
using System.Reflection;
using System.Diagnostics;
using CefSharp.WinForms;
using CefSharp;
using System.Text.RegularExpressions;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Newtonsoft.Json.Linq;

namespace 大连市___
{

    public partial class Form1 : Form
    {
        private double mapWidth; // 地图的宽度（像素）
        private double mapHeight; // 地图的高度（像素）
        private double westLng; // 地图的西经
        private double southLat; // 地图的南纬
        private double eastLng; // 地图的东经
        private double northLat; // 地图的北纬
        private (double, double) ConvertScreenPointToMapCoordinates(int mouseX, int mouseY)
        {
            // 计算经度和纬度的像素比例
            double lngPerPixel = (eastLng - westLng) / mapWidth;
            double latPerPixel = (northLat - southLat) / mapHeight;

            // 计算点击位置的经纬度
            double lng = westLng + (mouseX * lngPerPixel);
            double lat = northLat - (mouseY * latPerPixel);

            return (lat, lng);
        }
        public Form1()
        {
            ESRI.ArcGIS.RuntimeManager.Bind(ESRI.ArcGIS.ProductCode.Engine);
            InitializeComponent();

            //string mxdFilePath = "E:\\桌面\\GIS应用开发\\2024GIS应用开发--实习下发\\GIS应用开发--实习下发\\1.大连市。。。系统\\大连\\大连\\大连市.mxd";
            // 调用Loadmxd方法加载MXD文件
            //Loadmxd(mxdFilePath, axMapControl1.Map);
            pActiveView = axMapControl1.ActiveView;
            chromiumWebBrowser1.LoadUrl("http://localhost:8080/126.html?time=" + DateTime.Now.Ticks);
            chromiumWebBrowser2.LoadUrl("http://localhost:8080/收藏统计.html?time=" + DateTime.Now.Ticks);
            chromiumWebBrowser3.LoadUrl("http://localhost:8080/散点图.html?time=" + DateTime.Now.Ticks);
            axMapControl1.BringToFront();
            uiButton11.BringToFront();
            mapWidth = 42560.912196; // 假设地图宽度为800像素
            mapHeight = 42480.820157; // 假设地图高度为600像素
            westLng = 121.3507; // 地图的西经
            southLat = 38.50; // 地图的南纬
            eastLng = 121.3801; // 地图的东经
            northLat = 38.544; // 地图的北纬
        }
        //窗体大小
        private float X;//当前窗体的宽度
        private float Y;//当前窗体的高度
        private void setTag(Control cons)
        {
            foreach (Control con in cons.Controls)
            {
                con.Tag = con.Width + ":" + con.Height + ":" + con.Left + ":" + con.Top + ":" + con.Font.Size;
                if (con.Controls.Count > 0)
                    setTag(con);
            }
        }
        private void setControls(float newx, float newy, Control cons)
        {
            //遍历窗体中的控件，重新设置控件的值
            foreach (Control con in cons.Controls)
            {

                string[] mytag = con.Tag.ToString().Split(new char[] { ':' });//获取控件的Tag属性值，并分割后存储字符串数组
                float a = System.Convert.ToSingle(mytag[0]) * newx;//根据窗体缩放比例确定控件的值，宽度
                con.Width = (int)a;//宽度
                a = System.Convert.ToSingle(mytag[1]) * newy;//高度
                con.Height = (int)(a);
                a = System.Convert.ToSingle(mytag[2]) * newx;//左边距离
                con.Left = (int)(a);
                a = System.Convert.ToSingle(mytag[3]) * newy;//上边缘距离
                con.Top = (int)(a);
                Single currentSize = System.Convert.ToSingle(mytag[4]) * newy;//字体大小
                con.Font = new Font(con.Font.Name, currentSize, con.Font.Style, con.Font.Unit);
                if (con.Controls.Count > 0)
                {
                    setControls(newx, newy, con);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            X = this.Width;//获取窗体的宽度
            Y = this.Height;//获取窗体的高度
            setTag(this);//调用方法


            axToolbarControl1.BringToFront();
            //调整控件颜色区
            axMapControl1.BackColor = Color.FromArgb(0, 14, 48);
            axToolbarControl1.BackColor = Color.FromArgb(0, 14, 48);
            // 假设 axMapControl1 已经初始化
            if (axMapControl1 == null || pActiveView == null || pActiveView.FocusMap == null)
            {
                return;
            }


            LoadFavoritesFromFile(); // 在窗体加载时调用

            axMapControl1.OnMouseDown += axMapControl1_OnMouseDown;

        }
        private IActiveView pActiveView;
        //axMapControl1_OnMapReplaced

        private void axMapControl1_OnMapReplaced_1(object sender, IMapControlEvents2_OnMapReplacedEvent e)
        {
            axMapControl1.BackColor = Color.FromArgb(0, 14, 48);
        }
        private void axMapControl1_Resize(object sender, EventArgs e)
        {
            float newx = (this.Width) / X; //窗体宽度缩放比例
            float newy = (this.Height) / Y;//窗体高度缩放比例
            setControls(newx, newy, this);//随窗体改变控件大小
        }
        public enum GeoprocessingStatus
        {
            OK = 0,
            Cancelled = 1,
            Failed = 2,
            NotEnoughMemory = 3,
            Error = 4,
            // 可以根据需要添加更多状态码
        }


//生活圈点击选择功能
        private bool isCircleSelectActive = false;
        private IGeometry selectGeometry;
        private List<IFeature> selectedFeatures = new List<IFeature>();
        private List<FeatureAttributes> selectedFeatureAttributes = new List<FeatureAttributes>();

        // private IGeometryCollection selectedGeometries = new GeometryBagClass();
        private void uiButton3_Click(object sender, EventArgs e)
        {
            isCircleSelectActive = true;
        }
        private void uiButton4_Click(object sender, EventArgs e)
        {
            isCircleSelectActive = false;
            axMapControl1.Map.ClearSelection();
            axMapControl1.ActiveView.Refresh();
        }
        private void axMapControl1_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (isCircleSelectActive)
            {
                circleSelectre();
            }
        }

        /// 存储选中要素的集合

        private void circleSelectre()      //圆选
        {
            try
            {
                // 使用 axMapControl1.TrackCircle() 方法追踪用户绘制的圆形
                selectGeometry = axMapControl1.TrackCircle();
                selectGeometry.SpatialReference = axMapControl1.Map.SpatialReference;

                // 使用 SelectByShape 方法选择圆形区域内的所有要素
                axMapControl1.Map.SelectByShape(selectGeometry, null, false);
                axMapControl1.Refresh(esriViewDrawPhase.esriViewGeoSelection, null, null);

                // 保存选中的要素及其属性到JSON文件
                // string jsonpath = "E:\\桌面\\GIS应用开发\\AAA大实习\\文件存放\\selectedFeatures.json";
                SaveFeaturesToJson(jsonpath);
            }
            catch (Exception ex)
            {
                // 异常处理逻辑
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
        string jsonpath = @"D:\tools\java\tomcat\apache-tomcat-9.0.96-windows-x64\apache-tomcat-9.0.96\webapps\ROOT\selectedFeatures1.json";
        private void SaveFeaturesToJson(string filePath)
        {
            IMap map = axMapControl1.Map;
            StringBuilder jsonBuilder = new StringBuilder();
            jsonBuilder.Append("[");

            bool firstFeature = true;

            // 遍历所有图层
            for (int i = 0; i < map.LayerCount; i++)
            {
                ILayer layer = map.get_Layer(i);
                IFeatureLayer featureLayer = layer as IFeatureLayer;
                if (featureLayer != null)
                {
                    IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
                    ISelectionSet selectionSet = featureSelection.SelectionSet;
                    if (selectionSet != null && selectionSet.Count > 0)
                    {
                        ICursor cursor;
                        selectionSet.Search(null, false, out cursor);
                        IFeatureCursor featureCursor = cursor as IFeatureCursor;
                        IFeature feature = featureCursor.NextFeature();
                        while (feature != null)
                        {
                            if (!firstFeature)
                            {
                                jsonBuilder.Append(",");
                            }
                            else
                            {
                                firstFeature = false;
                            }

                            jsonBuilder.Append("{");
                            for (int j = 0; j < feature.Fields.FieldCount; j++)
                            {
                                IField field = feature.Fields.get_Field(j);
                                if (j > 0)
                                {
                                    jsonBuilder.Append(",");
                                }
                                jsonBuilder.AppendFormat("\"{0}\":{1}", field.Name, JsonConvert.SerializeObject(feature.get_Value(j)));
                            }
                            jsonBuilder.Append("}");

                            feature = featureCursor.NextFeature();
                        }

                        // 释放资源
                        Marshal.ReleaseComObject(featureCursor);
                        Marshal.ReleaseComObject(cursor);
                    }
                }
            }

            jsonBuilder.Append("]");
            File.WriteAllText(filePath, jsonBuilder.ToString());
        }

        public class FeatureAttributes
        {
            public int OID { get; set; }
            public Dictionary<string, object> Attributes { get; set; }

            public FeatureAttributes(int oid)
            {
                OID = oid;
                Attributes = new Dictionary<string, object>();
            }
        }
//分级查询功能
        private int classifyValue;
        private void uiCheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (uiCheckBox1.Checked)
            {
                // 用户勾选了 checkBox1，需要填充 comboBox2
                IFeatureLayer restaurantLayer = GetFeatureLayerByName("餐饮服务");
                if (restaurantLayer != null)
                {
                    classifyValue = 1;
                    FillComboBoxWithTypes(restaurantLayer, classifyValue);
                }
            }
            else
            {
                // 用户取消勾选 checkBox1，可以清空 comboBox2 或执行其他操作
                uiComboBox1.Items.Clear();
            }
        }
        private void uiCheckBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (uiCheckBox3.Checked)
            {
                // 用户勾选了 checkBox3，需要填充 comboBox2
                IFeatureLayer restaurantLayer = GetFeatureLayerByName("购物服务");
                if (restaurantLayer != null)
                {
                    classifyValue = 2;
                    FillComboBoxWithTypes(restaurantLayer, classifyValue);
                }
            }
            else
            {
                // 用户取消勾选 checkBox1，可以清空 comboBox2 或执行其他操作
                uiComboBox1.Items.Clear();
            }
        }
        private void uiCheckBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (uiCheckBox4.Checked)
            {
                // 用户勾选了 checkBox4，需要填充 comboBox2
                IFeatureLayer restaurantLayer = GetFeatureLayerByName("体育休闲服务");
                if (restaurantLayer != null)
                {
                    classifyValue = 3;
                    FillComboBoxWithTypes(restaurantLayer, classifyValue);
                }
            }
            else
            {
                // 用户取消勾选 checkBox1，可以清空 comboBox2 或执行其他操作
                uiComboBox1.Items.Clear();
            }
        }
        private void uiCheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (uiCheckBox2.Checked)
            {
                // 用户勾选了 checkBox4，需要填充 comboBox2
                IFeatureLayer restaurantLayer = GetFeatureLayerByName("医疗服务类");
                if (restaurantLayer != null)
                {
                    classifyValue = 6;
                    FillComboBoxWithTypes(restaurantLayer, classifyValue);
                }
            }
            else
            {
                // 用户取消勾选 checkBox1，可以清空 comboBox2 或执行其他操作
                uiComboBox1.Items.Clear();
            }
        }

        private void uiCheckBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (uiCheckBox5.Checked)
            {
                // 用户勾选了 checkBox4，需要填充 comboBox2
                IFeatureLayer restaurantLayer = GetFeatureLayerByName("教育服务类");
                if (restaurantLayer != null)
                {
                    classifyValue = 5;
                    FillComboBoxWithTypes(restaurantLayer, classifyValue);
                }
            }
            else
            {
                // 用户取消勾选 checkBox1，可以清空 comboBox2 或执行其他操作
                uiComboBox1.Items.Clear();
            }
        }

        private void uiCheckBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (uiCheckBox6.Checked)
            {
                // 用户勾选了 checkBox4，需要填充 comboBox2
                IFeatureLayer restaurantLayer = GetFeatureLayerByName("生活服务");
                if (restaurantLayer != null)
                {
                    classifyValue = 4;
                    FillComboBoxWithTypes(restaurantLayer, classifyValue);
                }
            }
            else
            {
                // 用户取消勾选 checkBox1，可以清空 comboBox2 或执行其他操作
                uiComboBox1.Items.Clear();
            }
        }

        //获取图层名称
        private IFeatureLayer GetFeatureLayerByName(string layerName)
        {
            for (int i = 0; i < axMapControl1.Map.LayerCount; i++)
            {
                ILayer layer = axMapControl1.Map.get_Layer(i);
                if (layer.Name == layerName)
                {
                    return layer as IFeatureLayer;
                }
            }
            return null; // 如果没有找到图层，返回 null
        }
        List<int> selectedFeaturesOIDs = new List<int>();

        private void FillComboBoxWithTypes(IFeatureLayer featureLayer, int classifyValue)
        {
            // 清空 comboBox1，准备填充新数据
            uiComboBox1.Items.Clear();

            // 从JSON文件中读取要素信息
            List<FeatureInfo> selectedFeatures = JsonConvert.DeserializeObject<List<FeatureInfo>>(System.IO.File.ReadAllText(jsonpath));

            // 如果没有选中要素或者文件为空，则清空comboBox1并返回
            if (selectedFeatures == null || selectedFeatures.Count == 0)
            {
                Console.WriteLine("1");
            }

            // 创建一个HashSet来存储唯一的类型值
            HashSet<string> uniqueTypes = new HashSet<string>();

            // 从JSON中筛选classify为指定classifyValue的要素，并提取Type字段
            foreach (var feature in selectedFeatures)
            {
                // 确保classify字段存在并且值为classifyValue
                if (feature.Classify == classifyValue)
                {
                    // 检查 type 是否为 null 或已存在于 uniqueTypes 中
                    if (!string.IsNullOrEmpty(feature.Type) && !uniqueTypes.Contains(feature.Type))
                    {
                        uniqueTypes.Add(feature.Type);
                    }
                }
            }
            // 将唯一类型添加到 uiComboBox1 中
            foreach (var type in uniqueTypes)
            {
                uiComboBox1.Items.Add(type);
            }
        }
        public class FeatureInfo
        {
            public int FID { get; set; }
            public string Name { get; set; }
            public string NamePY { get; set; }
            public string Type { get; set; }
            public string Code { get; set; }
            public string Address { get; set; }
            public string Telephone { get; set; }
            public int Classify { get; set; } // 添加Classify属性
        }
        
        private void uiComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (uiComboBox1.SelectedItem != null)
            {
                string selectedType = uiComboBox1.SelectedItem.ToString();
                FilluiComboBox2WithNames(selectedType);
            }
        }

        private void FilluiComboBox2WithNames(string type)
        {
            // 获取 comboBox1 中选中的 type
            string selectedType = type;

            // 如果没有选中任何 type，清空 comboBox2 并返回
            if (string.IsNullOrEmpty(selectedType))
            {
                uiComboBox2.Items.Clear();
                return;
            }

            // 从JSON文件中读取要素信息
            List<FeatureInfo> selectedFeatures = JsonConvert.DeserializeObject<List<FeatureInfo>>(System.IO.File.ReadAllText(jsonpath));

            // 创建一个List来存储选中类型的name值
            List<string> namesForSelectedType = new List<string>();

            // 筛选出type与comboBox1中选中的type相同的要素，并提取name字段
            foreach (var feature in selectedFeatures)
            {
                if (feature.Type == selectedType)
                {
                    if (!string.IsNullOrEmpty(feature.Name) && !namesForSelectedType.Contains(feature.Name))
                    {
                        namesForSelectedType.Add(feature.Name);
                    }
                }
            }

            // 清空 comboBox2，准备填充新数据
            uiComboBox2.Items.Clear();

            // 将筛选出的name添加到 uiComboBox2 中
            foreach (var name in namesForSelectedType)
            {
                uiComboBox2.Items.Add(name);
            }
        }

        private void uiComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (uiComboBox2.SelectedItem != null)
            {
                ClearHighlights();
                string selectedName = uiComboBox2.SelectedItem.ToString();
                HighlightRestaurantOnMap(selectedName);
            }
        }
        private void HighlightRestaurantOnMap(string name)
        {

            IFeatureLayer featureLayer;
            string layerName;

            switch (classifyValue)
            {
                case 1:
                    layerName = "餐饮服务";
                    break;
                case 2:
                    layerName = "购物服务";
                    break;
                case 3:
                    layerName = "体育休闲服务";
                    break;
                case 4:
                    layerName = "生活服务";
                    break;
                case 5:
                    layerName = "教育服务类";
                    break;
                case 6:
                    layerName = "医疗服务类";
                    break;
                // ... 其他case...
                default:
                    MessageBox.Show("未知的服务类型。");
                    return;
            }
            featureLayer = GetFeatureLayerByName(layerName);
            if (featureLayer == null)
            {
                MessageBox.Show("未找到指定的服务图层。");
                return;
            }

            IQueryFilter queryFilter = new QueryFilterClass();
            queryFilter.WhereClause = $"Name = '{name}' AND Classify = {classifyValue}"; // 使用classifyValue作为筛选条件
            queryFilter.SubFields = "SHAPE@";

            // 获取FeatureSelection接口
            IFeatureSelection featureSelection = featureLayer as IFeatureSelection;

            // 选择要素
            featureSelection.SelectFeatures(queryFilter, esriSelectionResultEnum.esriSelectionResultNew, false);
            // 转换为ISelectionSet接口，以便获取选择的要素集合
            ISelectionSet pSelectionSet = featureSelection.SelectionSet;

            // 检查是否有选择的要素
            if (pSelectionSet.Count == 0)
            {
                MessageBox.Show("没有查到数据。");
            }
            else
            {
                // 获取第一个要素的几何对象
                IFeature pFeature = featureLayer.FeatureClass.GetFeature(pSelectionSet.IDs.Next());
                IGeometry pGeometry = pFeature.Shape;

                // 获取要素的envelope
                IEnvelope pEnvelope = pGeometry.Envelope;

                // 计算新的envelope，使其在当前视野中居中
                double centerX = (pEnvelope.XMin + pEnvelope.XMax) / 2;
                double centerY = (pEnvelope.YMin + pEnvelope.YMax) / 2;
                double buffer = Math.Max(pEnvelope.Width, pEnvelope.Height) / 2; // 缓冲区为宽度和高度中较大的一半

                // 创建一个新的envelope，以要素为中心，加上缓冲区
                IEnvelope newEnvelope = new EnvelopeClass();
                newEnvelope.PutCoords(centerX - buffer, centerY - buffer, centerX + buffer, centerY + buffer);

                // 设置地图控件的显示范围为新的envelope
                axMapControl1.Extent = newEnvelope;

                // 刷新地图控件
                axMapControl1.Refresh();
            }
        }
        private void axMapControl1_OnMouseDown_1(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            if (isButtonPressed2)
            {
                DisplaySelectedFeaturesInDataGridView();
            }
            if(isCircleSelectActive){

                // 获取点击位置的屏幕坐标
                int mouseX = e.x;
                int mouseY = e.y;

                // 将屏幕坐标转换为地图坐标
                (double lat, double lng) = ConvertScreenPointToMapCoordinates(mouseX, mouseY);

                // 显示转换后的地图坐标
               // MessageBox.Show($"点击位置的地图坐标: ({lat}, {lng})");
                SaveCoordinatesToTxt(lat, lng);
            }
            
        }
        void SaveCoordinatesToTxt(double lat, double lng)
        {
            // 定义文件路径
            string filePath = @"E:\桌面\GIS应用开发\AAA大实习\文件存放\coordinates.txt";

            // 检查文件是否存在，如果不存在则创建文件并写入头部
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            using (StreamWriter writer = new StreamWriter(filePath, true)) // true表示追加模式
            {
               
                writer.WriteLine($"{lat},{lng}"); // 写入坐标
            }
        }
 //高亮显示设置
 //最短路径规划
        private void button3_Click(object sender, EventArgs e)
        {
            // 定义工作空间路径
            string workspacePath = "E:\\桌面\\GIS应用开发\\AAA大实习\\数据存放";

            // 打开工作空间
            IFeatureWorkspace featureWorkspace = OpenWorkspace(workspacePath);

            if (featureWorkspace != null)
            {
                // 定义网络数据集名称
                string networkDatasetName = "道路道路.shp";
                // 打开网络数据集
                INetworkDataset networkDataset = OpenNetworkDataset((IWorkspace)featureWorkspace, networkDatasetName);
                if (networkDataset != null)
                {
                    // 网络数据集成功打开，可以在这里继续进行其他操作，比如创建网络分析上下文等
                    MessageBox.Show("Network Dataset opened successfully.");
                }
                else
                {
                    MessageBox.Show("Failed to open Network Dataset.");
                }
            }
            else
            {
                MessageBox.Show("Failed to open Workspace.");
            }

        }

        // 实现 OpenWorkspace 方法
        private IFeatureWorkspace OpenWorkspace(string path)
        {
            IWorkspaceFactory pWorkspaceFactory = new AccessWorkspaceFactory();
            return pWorkspaceFactory.OpenFromFile(path, 0) as IFeatureWorkspace;
        }
        // 实现 OpenNetworkDataset 方法
        private INetworkDataset OpenNetworkDataset(IWorkspace workspace, string networkDatasetName)
        {
            IDatasetContainer2 pDatasetContainer2 = workspace as IDatasetContainer2;
            return pDatasetContainer2.get_DatasetByName(esriDatasetType.esriDTNetworkDataset, networkDatasetName) as INetworkDataset;
        }

//收藏功能
        private List<string> favoriteNames = new List<string>();
        string favoritepath = "E:\\桌面\\GIS应用开发\\AAA大实习\\文件存放\\favorites.json";
        private List<FeatureAttributes> favoriteFeatures = new List<FeatureAttributes>();
        private void uiButton1_Click(object sender, EventArgs e)//收藏按钮
        {
            SaveFavoritesToJson(favoritepath);
            //SaveFavoritesToFile();
        }
        //private List<string> favoriteNames1 = new List<string>();

        private HashSet<string> favoriteNames1 = new HashSet<string>();

        private void SaveFavoritesToJson(string favoritePath)
        {
            try
            {
                IMap map = axMapControl1.Map;
                List<Dictionary<string, object>> featuresList = new List<Dictionary<string, object>>();

                for (int i = 0; i < map.LayerCount; i++)
                {
                    ILayer layer = map.get_Layer(i);
                    IFeatureLayer featureLayer = layer as IFeatureLayer;
                    if (featureLayer != null)
                    {
                        IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
                        ISelectionSet selectionSet = featureSelection.SelectionSet;
                        if (selectionSet != null && selectionSet.Count > 0)
                        {
                            ICursor cursor = null;
                            IFeatureCursor featureCursor = null;
                            try
                            {
                                selectionSet.Search(null, false, out cursor);
                                featureCursor = cursor as IFeatureCursor;
                                IFeature feature = featureCursor.NextFeature();
                                while (feature != null)
                                {
                                    Dictionary<string, object> featureDict = new Dictionary<string, object>();
                                    for (int j = 0; j < feature.Fields.FieldCount; j++)
                                    {
                                        IField field = feature.Fields.get_Field(j);
                                        string fieldName = field.Name;
                                        object fieldValue = feature.get_Value(j);
                                        featureDict[fieldName] = fieldValue;

                                        if (fieldName.ToUpper() == "NAME")
                                        {
                                            string nameValue = fieldValue.ToString();
                                            if (!favoriteNames.Contains(nameValue))
                                            {
                                                favoriteNames.Add(nameValue);
                                                featuresList.Add(featureDict);
                                            }
                                        }
                                    }
                                    feature = featureCursor.NextFeature();
                                }
                            }
                            finally
                            {
                                if (featureCursor != null) Marshal.ReleaseComObject(featureCursor);
                                if (cursor != null) Marshal.ReleaseComObject(cursor);
                            }
                        }
                    }
                }

                AppendFeaturesToJsonFile(favoritePath, featuresList);

                SaveFavoritesToFile();
                UpdateComboBoxWithFavorites();
            }
            catch (Exception ex)
            {
                // 处理异常，例如记录日志或通知用户
            }
        }

        private void AppendFeaturesToJsonFile(string filePath, List<Dictionary<string, object>> featuresList)
        {
            // 读取现有的JSON文件内容
            List<Dictionary<string, object>> existingFeatures = new List<Dictionary<string, object>>();
            if (File.Exists(filePath))
            {
                string jsonContent = File.ReadAllText(filePath);
                if (!string.IsNullOrWhiteSpace(jsonContent))
                {
                    existingFeatures = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(jsonContent);
                }
            }

            // 检查并添加新的特征，避免重复
            foreach (var feature in featuresList)
            {
                // 检查existingFeatures列表中是否已存在具有相同name的特征
                bool isFeatureExists = existingFeatures.Any(f => f.ContainsKey("name") && f["name"].Equals(feature["name"]));
                if (!isFeatureExists)
                {
                    existingFeatures.Add(feature);
                }
            }

            // 序列化并保存更新后的特征列表到JSON文件
            string updatedJsonContent = JsonConvert.SerializeObject(existingFeatures, Formatting.Indented);
            File.WriteAllText(filePath, updatedJsonContent);
        }

        // 假设这个方法用于从uiComboBox2.SelectedItem获取IFeature对象

        private void UpdateComboBoxWithFavorites()//收藏进combox
        {
            string filePath = "E:\\桌面\\GIS应用开发\\AAA大实习\\数据存放2\\收藏.txt"; // 定义文件路径
            if (File.Exists(filePath)) // 检查文件是否存在
            {
                string[] lines = File.ReadAllLines(filePath); // 读取所有行
                uiComboBox3.Items.Clear(); // 清空ComboBox的现有项
                foreach (string line in lines)
                {
                    uiComboBox3.Items.Add(line); // 将每行添加到ComboBox
                }
            }
        }

        private void HighlightFeatureByName(string name)//高亮显示
        {
            // 遍历所有图层
            for (int i = 0; i < axMapControl1.Map.LayerCount; i++)
            {
                ILayer layer = axMapControl1.Map.get_Layer(i);

                // 检查图层是否为要素图层
                IFeatureLayer featureLayer = layer as IFeatureLayer;
                if (featureLayer != null)
                {
                    IQueryFilter queryFilter = new QueryFilterClass();
                    queryFilter.WhereClause = "Name = '" + name + "'"; // 设置查询条件为选中的名称
                    queryFilter.SubFields = "SHAPE@"; // 查询几何字段以在地图上定位

                    // 获取FeatureSelection接口
                    IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
                    // 选择要素
                    featureSelection.SelectFeatures(queryFilter, esriSelectionResultEnum.esriSelectionResultNew, false);
                    ISelectionSet selectionSet = featureSelection.SelectionSet;

                    // 检查是否有选择的要素
                    if (selectionSet.Count > 0)
                    {
                        // 获取第一个要素的几何对象
                        IFeature feature = featureLayer.FeatureClass.GetFeature(selectionSet.IDs.Next());
                        IGeometry geometry = feature.Shape;

                        // 获取要素的envelope
                        IEnvelope envelope = geometry.Envelope;

                        // 计算新的envelope，使其在当前视野中居中
                        double centerX = (envelope.XMin + envelope.XMax) / 2;
                        double centerY = (envelope.YMin + envelope.YMax) / 2;
                        double buffer = Math.Max(envelope.Width, envelope.Height) / 2;

                        // 创建一个新的envelope，以要素为中心，加上缓冲区
                        IEnvelope newEnvelope = new EnvelopeClass();
                        newEnvelope.PutCoords(centerX - buffer, centerY - buffer, centerX + buffer, centerY + buffer);

                        // 设置地图控件的显示范围为新的envelope
                        axMapControl1.Extent = newEnvelope;

                        // 刷新地图控件
                        axMapControl1.Refresh();

                        // 找到要素后，可以停止搜索其他图层
                        break;


                    }
                }
            }
        }
        private void uiComboBox3_SelectedIndexChanged(object sender, EventArgs e)//选中后高亮显示
        {
            axMapControl1.Map.ClearSelection();
            axMapControl1.ActiveView.Refresh();
            if (uiComboBox3.SelectedItem != null)
            {
                string selectedFavorite = uiComboBox3.SelectedItem.ToString();
                HighlightFeatureByName(selectedFavorite);
            }
        }
        private void uiButton2_Click(object sender, EventArgs e)//移除按钮
        {
            if (uiComboBox3.SelectedItem != null)
            {
                string selectedName = uiComboBox3.SelectedItem.ToString();
                DeleteFavoriteFromJson(favoritepath, selectedName);
                LoadFavoritesFromFile();
            }
        }
        private void DeleteFavoriteFromJson(string filePath, string selectedName)//从json移除
        {
            // 读取JSON文件
            string jsonContent = File.ReadAllText(filePath);
            List<FeatureAttributes> favorites = JsonConvert.DeserializeObject<List<FeatureAttributes>>(jsonContent);

            // 查找并删除选中的要素（基于名称）
            favorites.RemoveAll(f => f.Attributes.ContainsKey("name") && f.Attributes["name"].ToString() == selectedName);

            // 将更新后的列表写回JSON文件
            string updatedJsonContent = JsonConvert.SerializeObject(favorites, Formatting.Indented);
            File.WriteAllText(filePath, updatedJsonContent);

            // 更新favoriteNames列表和TXT文件
            favoriteNames.RemoveAll(name => name == selectedName);
            SaveFavoritesToFile();
        }


        private void SaveFavoritesToFile()//收藏进列表
        {
            string filePath = "E:\\桌面\\GIS应用开发\\AAA大实习\\数据存放2\\收藏.txt"; // 定义文件路径
            File.WriteAllLines(filePath, favoriteNames); // 将收藏列表写入文件
            //UpdateComboBoxWithFavorites();
        }
        private void LoadFavoritesFromFile()//从列表移除
        {
            string filePath = "E:\\桌面\\GIS应用开发\\AAA大实习\\数据存放2\\收藏.txt"; // 定义文件路径
            if (File.Exists(filePath))
            {
                favoriteNames = new List<string>(File.ReadAllLines(filePath)); // 从文件读取收藏列表
                UpdateComboBoxWithFavorites(); // 更新ComboBox显示
            }
            else
            {
                favoriteNames = new List<string>(); // 如果文件不存在，则初始化为空列表
            }
        }

//读取统计数据，绘制统计图表
        private void uiButton5_Click(object sender, EventArgs e)
        {
            // 读取原始JSON文件
            string jsonData = File.ReadAllText(@"D:\tools\java\tomcat\apache-tomcat-9.0.96-windows-x64\apache-tomcat-9.0.96\webapps\ROOT\selectedFeatures1.json");
            // 反序列化JSON到对象列表
            List<DataItem> items = JsonConvert.DeserializeObject<List<DataItem>>(jsonData);

            // 初始化计数器
            int count1 = 0, count2 = 0, count3 = 0, count4 = 0, count5 = 0, count6 = 0;

            // 计算每个分类的数量
            foreach (var item in items)
            {
                switch (item.classify)
                {
                    case 1:
                        count1++;
                        break;
                    case 2:
                        count2++;
                        break;
                    case 3:
                        count3++;
                        break;
                    case 4:
                        count4++;
                        break;
                    case 5:
                        count5++;
                        break;
                    case 6:
                        count6++;
                        break;
                }
            }

            // 创建一个新的对象来保存计数结果
            ClassificationCount counts = new ClassificationCount
            {
                Count1 = count1,
                Count2 = count2,
                Count3 = count3,
                Count4 = count4,
                Count5 = count5,
                Count6 = count6
            };

            // 将结果序列化为JSON字符串
            string outputJson = JsonConvert.SerializeObject(counts, Formatting.Indented);

            // 将结果写入新的JSON文件
            File.WriteAllText("D:\\tools\\java\\tomcat\\apache-tomcat-9.0.96-windows-x64\\apache-tomcat-9.0.96\\webapps\\ROOT\\classification_counts.json", outputJson);
            var cachePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CefSharp.Cache");
            if (Directory.Exists(cachePath))
            {
                Directory.Delete(cachePath, true);
            }
            //chromiumWebBrowser1.Reload();
            var settings = new CefSettings();
            settings.CachePath = null; // 禁用缓存
            //Cef.Initialize(settings);
            chromiumWebBrowser1.LoadUrl("http://localhost:8080/126.html");
            chromiumWebBrowser1.Reload(true);
            //MessageBox.Show("JSON file with classification counts has been created.");
        }


        public class DataItem
        {
            public int classify { get; set; }
            // 可以根据需要添加其他属性
        }

        public class ClassificationCount
        {
            public int Count1 { get; set; }
            public int Count2 { get; set; }
            public int Count3 { get; set; }
            public int Count4 { get; set; }
            public int Count5 { get; set; }
            public int Count6 { get; set; }
        }

//足迹显示
        private void uiButton6_Click(object sender, EventArgs e)
        {
            HighlightAllFavorites();
        }
        private void HighlightAllFavorites()
        {
            // 清除之前的选中状态
            axMapControl1.Map.ClearSelection();

            // 读取收藏夹文本文件
            string filePath = @"E:\桌面\GIS应用开发\AAA大实习\数据存放2\收藏.txt";
            List<string> favoriteNames = new List<string>();

            // 读取文件中的每一行
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    // 假设每行是一个地名，添加到收藏夹列表
                    favoriteNames.Add(line);
                }
            }

            // 遍历收藏夹列表并高亮显示每个地名
            foreach (string favorite in favoriteNames)
            {
                // 高亮显示每个地名，但不刷新地图控件
                HighlightFeatureByName(favorite, false);
            }

            // 最后刷新地图控件以显示所有选中效果
            axMapControl1.ActiveView.Refresh();
        }

        // 修改 HighlightFeatureByName 方法以接受一个额外的参数来控制是否刷新地图控件
        private void HighlightFeatureByName(string name, bool refreshMap)
        {
            // 遍历所有图层
            for (int i = 0; i < axMapControl1.Map.LayerCount; i++)
            {
                ILayer layer = axMapControl1.Map.get_Layer(i);

                // 检查图层是否为要素图层
                IFeatureLayer featureLayer = layer as IFeatureLayer;
                if (featureLayer != null)
                {
                    IQueryFilter queryFilter = new QueryFilterClass();
                    queryFilter.WhereClause = "Name = '" + name + "'"; // 设置查询条件为选中的名称
                    queryFilter.SubFields = "SHAPE@"; // 查询几何字段以在地图上定位

                    // 获取FeatureSelection接口
                    IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
                    // 选择要素
                    featureSelection.SelectFeatures(queryFilter, esriSelectionResultEnum.esriSelectionResultAdd, false);

                    // 如果需要刷新地图控件
                    if (refreshMap)
                    {
                        axMapControl1.ActiveView.Refresh();
                    }
                }
            }
        }
        private void ClearHighlights()
        {
            // 遍历所有图层
            for (int i = 0; i < axMapControl1.Map.LayerCount; i++)
            {
                ILayer layer = axMapControl1.Map.get_Layer(i);

                // 检查图层是否为要素图层
                IFeatureLayer featureLayer = layer as IFeatureLayer;
                if (featureLayer != null)
                {
                    // 获取FeatureSelection接口
                    IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
                    if (featureSelection != null)
                    {
                        // 清除该图层的选中状态
                        featureSelection.Clear();
                    }
                }
            }

            // 刷新地图控件以显示清除选中效果
            axMapControl1.ActiveView.Refresh();
        }
//绘制活动热力图
        private double cellSize = 5;
        //设置像元大小
        private double radioDis = 30;
        //设置搜索半径
        private object Missing = Type.Missing;
        private object cellSizeObj;
        private object radioDisObj;
        private object extentProviderObj;
        private IRasterAnalysisEnvironment rasterEnv;//环境分析对象
        private IDensityOp densityOp;
        //密度分析对象
        private IFeatureClass featureClass;
        private IFeatureClassDescriptor featureDes;
        private IGeoDataset inGeoDataset;
        //输入数据集
        private IGeoDataset outGeoDataset;

        private bool isLayerAdded = false; // 跟踪图层是否已添加
        private ILayer layer; // 存储添加的图层引用
        private List<ILayer> layersList = new List<ILayer>();
        private IMap map;
        private List<ILayer> addedLayers = new List<ILayer>();
        private void uiButton7_Click(object sender, EventArgs e)
        {
                // 执行分析和添加图层的操作
                AnalyzeSelectedFeatures();
                ClearHighlights();
            
        }
        private void uiButton13_Click(object sender, EventArgs e)
        {
            // 移除所有添加的图层
            foreach (ILayer layer in addedLayers)
            {
                RemoveLayer(layer);
            }
            addedLayers.Clear(); // 清空图层列表
            axMapControl1.ActiveView.Refresh(); // 刷新视图
        }
        private void RemoveLayer(ILayer layer)
        {
            if (axMapControl1 != null && axMapControl1.Map != null)
            {
                IMap map = axMapControl1.Map;
                if (map != null)
                {
                    // 删除图层
                    map.DeleteLayer(layer);
                }
            }
        }
        private void AnalyzeSelectedFeatures()
        {
            // 获取地图中的选中要素
            ISelection selection = axMapControl1.Map.FeatureSelection;
            IEnumFeature enumFeature = selection as IEnumFeature;
            //enumFeature.Reset(); // 确保从枚举器的开始位置进行迭代
            densityOp = new RasterDensityOpClass();
            //densityOp = rasterEnv as IDensityOp;
            // 检查是否成功获取到选中的要素
            if (enumFeature == null)
            {
                // 输出获取选中要素失败的信息
                //MessageBox.Show("无法获取选中的要素，请确保地图上有选中的要素。");
                return; // 退出方法，不继续执行后续代码
            }

            
            //IGeoDataset outGeoDataset = null;
            cellSizeObj = cellSize;
            radioDisObj = radioDis;
            // 设置分析环境

            rasterEnv = densityOp as IRasterAnalysisEnvironment;
            rasterEnv.SetCellSize(esriRasterEnvSettingEnum.esriRasterEnvValue, cellSize);
            //rasterEnv.SetExtent(esriRasterEnvSettingEnum.esriRasterEnvValue, radioDis);

            IFeature feature;
            IFeatureClass featureClass;
            while (enumFeature.Next() != null)
            {
                feature = enumFeature.Next();
                if (feature == null)
                {
                    //MessageBox.Show("没有选中的要素。");
                    return;
                }
                // 获取要素类
                featureClass = feature.Class as IFeatureClass;
                if (featureClass == null)
                {
                   // MessageBox.Show("无法获取要素类。");
                    return;
                }

                // 获取要素类的地理数据集
                IGeoDataset geoDataset = featureClass as IGeoDataset;
                if (geoDataset == null)
                {
                    //MessageBox.Show("要素类不是地理数据集。");
                    return;
                }
                try
                {
                    outGeoDataset = densityOp.KernelDensity(geoDataset, ref radioDisObj, Missing);
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("核密度分析失败: " + ex.Message);
                    return;
                }

                // 检查输出是否成功
                if (outGeoDataset == null)
                {
                    //MessageBox.Show("核密度分析没有产生输出。");
                    return;
                }
                if (!isLayerAdded)
                {
                    ShowResult(outGeoDataset, "KernelDensity");
                    isLayerAdded = false;
                }
                else
                {
                    isLayerAdded = true;
                }

            }
        }
        private void ShowResult(IGeoDataset geoDataset, string densityType)
        {
            IRaster raster = (IRaster)geoDataset;
            IRasterLayer rasterLayer = new RasterLayerClass();
            rasterLayer.CreateFromRaster(raster);
            rasterLayer.Name = densityType;

            // 创建一个算法颜色坡度对象
            IAlgorithmicColorRamp algColorRamp = new AlgorithmicColorRampClass();

            // 创建起始颜色对象（浅蓝色）
            IRgbColor startColor = new RgbColorClass();
            startColor.Red = 173;
            startColor.Green = 216;
            startColor.Blue = 230; // 浅蓝色

            // 创建终止颜色对象
            IRgbColor endColor = new RgbColorClass();
            endColor.Red = 30; 
            endColor.Green = 70; 
            endColor.Blue = 130;

            // 设置算法颜色坡度的起止颜色属性
            algColorRamp.FromColor = startColor;
            algColorRamp.ToColor = endColor;

            // 设置梯度类型
            algColorRamp.Algorithm = esriColorRampAlgorithm.esriCIELabAlgorithm;

            // 设置颜色带颜色数量
            algColorRamp.Size = 256; // 可以根据需要调整颜色数量

            // 创建颜色带
            bool bTrue = true;
            algColorRamp.CreateRamp(out bTrue);

            // 获取栅格渲染器并设置颜色坡度
            IRasterRenderer rasterRenderer = new RasterStretchColorRampRendererClass();
            ((IRasterStretchColorRampRenderer)rasterRenderer).ColorRamp = algColorRamp;

            // 将栅格渲染器应用到图层
            rasterLayer.Renderer = rasterRenderer;

            // 将图层添加到地图控件
            axMapControl1.AddLayer(rasterLayer);
            axMapControl1.ActiveView.Refresh();
            addedLayers.Add(rasterLayer);
        }

        private void chromiumWebBrowser1_FrameLoadEnd_1(object sender, FrameLoadEndEventArgs e)
        {
            //string source = await chrome.GetSourceAsync();
            if (e.Frame.IsMain)
            {
                // 注入CSS代码以隐藏滚动条
                string cssToHideScrollbars = "::-webkit-scrollbar { display: none; }";
                chromiumWebBrowser1.ExecuteScriptAsync("var style = document.createElement('style'); style.type = 'text/css'; style.innerHTML = '" + cssToHideScrollbars + "'; document.head.appendChild(style);");
            }
        }
//收藏统计
        private void uiButton8_Click(object sender, EventArgs e)
        {
            // 读取原始JSON文件
            string jsonData = File.ReadAllText("E:\\桌面\\GIS应用开发\\AAA大实习\\文件存放\\favorites.json");
            // 反序列化JSON到对象列表
            List<DataItem> items = JsonConvert.DeserializeObject<List<DataItem>>(jsonData);

            // 初始化计数器
            int num1 = 0, num2 = 0, num3 = 0, num4 = 0, num5 = 0, num6 = 0;

            // 计算每个分类的数量
            foreach (var item in items)
            {
                switch (item.classify)
                {
                    case 1:
                        num1++;
                        break;
                    case 2:
                        num2++;
                        break;
                    case 3:
                        num3++;
                        break;
                    case 4:
                        num4++;
                        break;
                    case 5:
                        num5++;
                        break;
                    case 6:
                        num6++;
                        break;
                }
            }

            // 创建一个新的对象来保存计数结果
            ClassificationCount2 nums = new ClassificationCount2
            {
                Num1 = num1,
                Num2 = num2,
                Num3 = num3,
                Num4 = num4,
                Num5 = num5,
                Num6 = num6
            };

            // 将结果序列化为JSON字符串
            string outputJson = JsonConvert.SerializeObject(nums, Formatting.Indented);

            // 将结果写入新的JSON文件
            File.WriteAllText("D:\\tools\\java\\tomcat\\apache-tomcat-9.0.96-windows-x64\\apache-tomcat-9.0.96\\webapps\\ROOT\\favorites_counts.json", outputJson);
            var cachePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CefSharp.Cache");
            if (Directory.Exists(cachePath))
            {
                Directory.Delete(cachePath, true);
            }
            var settings = new CefSettings();
            settings.CachePath = null; // 禁用缓存
            //chromiumWebBrowser1.Reload();
            chromiumWebBrowser2.LoadUrl("http://localhost:8080/收藏统计.html");
            chromiumWebBrowser2.Reload(true);
            //MessageBox.Show("JSON file with classification counts has been created.");
        }

        public class ClassificationCount2
        {
            public int Num1 { get; set; }
            public int Num2 { get; set; }
            public int Num3 { get; set; }
            public int Num4 { get; set; }
            public int Num5 { get; set; }
            public int Num6 { get; set; }
        }
        private void chromiumWebBrowser1_LoadingStateChanged_1(object sender, LoadingStateChangedEventArgs e) { }

        private void chromiumWebBrowser2_FrameLoadEnd(object sender, FrameLoadEndEventArgs e)
        {
            //string source = await chrome.GetSourceAsync();
            if (e.Frame.IsMain)
            {
                // 注入CSS代码以隐藏滚动条
                string cssToHideScrollbars = "::-webkit-scrollbar { display: none; }";
                chromiumWebBrowser2.ExecuteScriptAsync("var style = document.createElement('style'); style.type = 'text/css'; style.innerHTML = '" + cssToHideScrollbars + "'; document.head.appendChild(style);");
            }
        }

//图查属性
        private bool isButtonPressed2 = false;
        private bool jux = false;
        private void uiButton9_Click(object sender, EventArgs e)
        {
            if (axMapControl1.Map == null || axMapControl1.Map.LayerCount == 0)
            {
                MessageBox.Show("请先加载地图数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            isButtonPressed2 = true;
            //DisplaySelectedFeaturesInDataGridView();

        }
 
        private void DisplaySelectedFeaturesInDataGridView()//绘制矩形
        {
            if (isButtonPressed2)
            {
                axMapControl1.CurrentTool = null;
                // 获取用户通过鼠标绘制的矩形几何形状
                IGeometry pGeometry = this.axMapControl1.TrackRectangle();
                if (pGeometry == null || pGeometry.IsEmpty)
                {
                    MessageBox.Show("绘制的矩形不正确或为空，请重新绘制。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    // 获取地图控件的所有图层
                    IEnumLayer layers = axMapControl1.Map.get_Layers(null, true);
                    ILayer layer;
                    layers.Reset();
                    while ((layer = layers.Next()) != null)
                    {
                        // 检查图层类型是否为 IFeatureLayer
                        IFeatureLayer featureLayer = layer as IFeatureLayer;
                        if (featureLayer != null)
                        {
                            // 创建空间过滤器，用于选择完全位于矩形内的要素
                            ISpatialFilter spatialFilter = new SpatialFilterClass();
                            spatialFilter.Geometry = pGeometry;
                            spatialFilter.SpatialRel = esriSpatialRelEnum.esriSpatialRelContains; // 使用Contains确保要素完全位于矩形内
                            spatialFilter.SubFields = "*"; // 获取所有字段
                            spatialFilter.WhereClause = ""; // 不应用额外的条件

                            // 查询被框选中的要素
                            IFeatureCursor featureCursor = featureLayer.Search(spatialFilter, false);
                            IFeature feature;
                            List<IFeature> selectedFeatures = new List<IFeature>();

                            while ((feature = featureCursor.NextFeature()) != null)
                            {
                                selectedFeatures.Add(feature);
                            }

                            // 释放COM对象
                            Marshal.ReleaseComObject(featureCursor);

                            // 如果找到了被框选中的要素，则进行后续操作
                            if (selectedFeatures.Count > 0)
                            {
                                // 填充DataGridView
                                FillDataGridView(selectedFeatures, featureLayer);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("选择要素时发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            isButtonPressed2 = false;
        }
        private void FillDataGridView(List<IFeature> selectedFeatures, IFeatureLayer featureLayer)
        {
            Form2 form2 = new Form2(this);
            form2.Owner = this;
            DataGridView dgv = form2.uiDataGridView1;

            // 清空现有的列和行
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            // 设置DataGridView的列数为第一个要素的字段数量
            int ColumnCount = featureLayer.FeatureClass.Fields.FieldCount;
            dgv.ColumnCount = ColumnCount;

            // 遍历字段，用于设置列头的名称和列宽
            for (int m = 0; m < ColumnCount; m++)
            {
                IField field = featureLayer.FeatureClass.Fields.get_Field(m);
                dgv.Columns[m].HeaderText = field.AliasName;
                dgv.Columns[m].Name = field.Name;
                dgv.Columns[m].Width = 150; // 设置列宽为150，你可以根据需要调整这个值
            }

            // 设置DataGridView的行数为被框选中的要素数量
            dgv.RowCount = selectedFeatures.Count;

            // 在添加行后设置行高
            foreach (DataGridViewRow row in dgv.Rows)
            {
                row.Height = 60; // 设置行高为60，你可以根据需要调整这个值
            }

            // 遍历要素，填充DataGridView的单元格
            for (int i = 0; i < selectedFeatures.Count; i++)
            {
                IFeature pFeature = selectedFeatures[i];
                for (int j = 0; j < ColumnCount; j++)
                {
                    // 填充字段值
                    dgv[j, i].Value = pFeature.get_Value(j)?.ToString();
                }
            }

            // 禁用自动行高调整
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // 显示Form2
            form2.Show();
        }

//搜索查询

        private void uiButton10_Click(object sender, EventArgs e)
        {
            ClearHighlights();
            if (axMapControl1.Map == null || axMapControl1.Map.LayerCount == 0)
            {
                MessageBox.Show("请先加载地图数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                IFeatureLayer pFeatureLayer = null;
                IFeatureSelection pFeatureSelection = null;
                IFeatureLayerDefinition pFDefinition = null;

                // 遍历图层
                IEnumLayer layers = axMapControl1.Map.get_Layers(null, true);
                layers.Reset();
                while ((pFeatureLayer = layers.Next() as IFeatureLayer) != null)
                {
                    if (pFeatureLayer == null) continue; // 忽略非要素图层

                    pFeatureSelection = pFeatureLayer as IFeatureSelection;
                    pFDefinition = pFeatureLayer as IFeatureLayerDefinition;

                    // 创建查询过滤器
                    IQueryFilter pQueryFilter = new QueryFilter();
                    pQueryFilter.WhereClause = "name = '" + uiTextBox1.Text.Replace("'", "''") + "'"; // 防止SQL注入

                    // 根据查询条件选择要素
                    pFeatureSelection.SelectFeatures(pQueryFilter, esriSelectionResultEnum.esriSelectionResultNew, false);

                    // 设置高亮颜色
                    IRgbColor pRgbColor = new RgbColorClass();
                    pRgbColor.Red = 255; // 设置红色为高亮颜色
                    //pFeatureLayer.SelectionColor = pRgbColor;

                    // 刷新地图控件以显示高亮要素
                    axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGeoSelection, null, null);
                }
            }
            catch (Exception ex)
            {
                // 异常处理，弹出错误信息
                MessageBox.Show("发生错误：" + ex.Message);
            }
        }
//散点图
        private void uiButton11_Click(object sender, EventArgs e)
        {
            string inputJsonFilePath = @"D:\tools\java\tomcat\apache-tomcat-9.0.96-windows-x64\apache-tomcat-9.0.96\webapps\ROOT\selectedFeatures1.json"; // 输入的JSON文件路径
            string outputJsonFilePath = @"D:\tools\java\tomcat\apache-tomcat-9.0.96-windows-x64\apache-tomcat-9.0.96\webapps\ROOT\selectedFeaturesConverted.json"; // 输出的JSON文件路径

            // 读取输入的JSON文件
            string jsonContent = File.ReadAllText(inputJsonFilePath);

            // 解析JSON内容
            JArray jsonArray = JArray.Parse(jsonContent);

            // 创建一个新的JArray来保存特定格式的数据
            JArray filteredJsonArray = new JArray();

            // 遍历JSON数组中的每个元素
            foreach (JObject item in jsonArray.Children<JObject>())
            {
                // 检查对象是否包含'name'键，但不包含'Name'键
                if (item.ContainsKey("name") && !item.ContainsKey("Name"))
                {
                    // 如果符合条件，则添加到新的JArray中
                    filteredJsonArray.Add(item);
                }
            }

            // 将过滤后的数据写入新的JSON文件
            File.WriteAllText(outputJsonFilePath, filteredJsonArray.ToString(Formatting.Indented));



            string inputFilePath = @"D:\tools\java\tomcat\apache-tomcat-9.0.96-windows-x64\apache-tomcat-9.0.96\webapps\ROOT\selectedFeaturesConverted.json"; // 替换为您的输入文件路径
            string outputFilePath = @"D:\tools\java\tomcat\apache-tomcat-9.0.96-windows-x64\apache-tomcat-9.0.96\webapps\ROOT\selectedFeaturesConverted2.json"; // 替换为您的输出文件路径

            // 读取输入的JSON文件
            string jsonInput = File.ReadAllText(inputFilePath);

            // 解析JSON数据
            List<Feature> features = JsonConvert.DeserializeObject<List<Feature>>(jsonInput);

            // 转换数据格式
            List<ConvertedFeature> convertedFeatures = new List<ConvertedFeature>();
            foreach (var feature in features)
            {
                convertedFeatures.Add(new ConvertedFeature
                {
                    name = feature.name,
                    classify = feature.classify, // 添加classify属性
                    value = new List<double> { feature.X.ToDouble(), feature.Y.ToDouble() }
                });
            }

            // 将转换后的数据序列化为JSON字符串
            string jsonOutput = JsonConvert.SerializeObject(convertedFeatures, Formatting.Indented);

            // 将JSON字符串写入到指定的文件路径
            File.WriteAllText(outputFilePath, jsonOutput);
            //chromiumWebBrowser1.Reload();
            var settings = new CefSettings();
            settings.CachePath = null; // 禁用缓存
            //Cef.Initialize(settings);
            chromiumWebBrowser3.LoadUrl("http://localhost:8080/散点图.html");
            chromiumWebBrowser3.Reload(true);
        }
//距离计算
        private void uiButton12_Click(object sender, EventArgs e)
        {
            try
            {
                //string na = "haole";
                // 获取被选中要素的name
                List<string> selectedNames = GetSelectedFeatureNames();
                if (selectedNames == null || selectedNames.Count == 0)
                {
                    //MessageBox.Show("No selected features.");
                    return;
                }
               // MessageBox.Show("yes"); // 显示有选中的要素


                // 遍历JSON文件，找到这些name对应的坐标
                FindCoordinatesByFeatureName(selectedNames, @"D:\tools\java\tomcat\apache-tomcat-9.0.96-windows-x64\apache-tomcat-9.0.96\webapps\ROOT\selectedFeaturesConverted2.json");
            }
            catch (Exception ex)
            {
                // 处理异常，例如记录日志或通知用户
                MessageBox.Show(ex.Message);
            }
        }
        private List<string> GetSelectedFeatureNames()
        {
            List<string> selectedNames = new List<string>();
            IMap map = axMapControl1.Map;

            for (int i = 0; i < map.LayerCount; i++)
            {
                ILayer layer = map.get_Layer(i);
                IFeatureLayer featureLayer = layer as IFeatureLayer;
                if (featureLayer != null)
                {
                    IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
                    ISelectionSet selectionSet = featureSelection.SelectionSet;
                    if (selectionSet != null && selectionSet.Count > 0)
                    {
                        ICursor cursor = null;
                        IFeatureCursor featureCursor = null;
                        try
                        {
                            selectionSet.Search(null, false, out cursor);
                            featureCursor = cursor as IFeatureCursor;
                            IFeature feature = featureCursor.NextFeature();
                            while (feature != null)
                            {
                                string nameValue = feature.get_Value(feature.Fields.FindField("NAME")).ToString();
                                selectedNames.Add(nameValue);
                                feature = featureCursor.NextFeature();
                            }
                        }
                        finally
                        {
                            if (featureCursor != null) Marshal.ReleaseComObject(featureCursor);
                            if (cursor != null) Marshal.ReleaseComObject(cursor);
                        }
                    }
                }
            }
            return selectedNames;
        }

        // 根据特征名称查找坐标的方法
        private void FindCoordinatesByFeatureName(List<string> featureNames, string jsonFilePath)
        {
            // 读取JSON文件
            string json = File.ReadAllText(jsonFilePath);
            // 解析JSON数据
            JArray jsonArray = JArray.Parse(json);
            
            // 遍历所有选中的要素名称
            foreach (string featureName in featureNames)
            {
                //MessageBox.Show($"Searching for feature name: {featureName}");

                bool found = false;
                // 遍历JSON数组
                foreach (JObject item in jsonArray)
                {
                    // 获取name字段
                    string name = item["name"].ToString();
                    // 检查name是否匹配
                    if (name == featureName)
                    {
                        found = true;
                        // 获取坐标
                        JArray value = (JArray)item["value"];
                        double longitude = (double)value[0];
                        double latitude = (double)value[1];

                        // 输出坐标
                        //MessageBox.Show($"Name: {name}, Coordinates: ({longitude}, {latitude})");

                        // 计算与文件中坐标的距离
                        double distance = CalculateDistance(new double[] { latitude, longitude }, "E:\\桌面\\GIS应用开发\\AAA大实习\\文件存放\\coordinates.txt");
                        MessageBox.Show($"到{name}的距离是{distance} km"); // 使用MessageBox显示距离
                        break; // 找到匹配项后跳出循环
                    }
                }

                // 如果没有找到匹配项，输出未找到的消息
                if (!found)
                {
                    MessageBox.Show($"Feature name '{featureName}' not found in JSON data.");
                }
            }
        }

        // Haversine公式计算两点间距离
        private double CalculateDistance(double[] coord1, string filePath)
        {
            double[] coord2 = ReadCoordinatesFromFile(filePath);

            const double EarthRadiusKm = 63710;

            double dLat = Math.PI / 180 * (coord2[0] - coord1[0]);
            double dLon = Math.PI / 180 * (coord2[1] - coord1[1]);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(Math.PI / 180 * coord1[0]) * Math.Cos(Math.PI / 180 * coord2[0]) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = EarthRadiusKm * c;

            return distance;
            
        }

        // 从文件中读取坐标
        private double[] ReadCoordinatesFromFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            double[] coords = new double[2];
            if (lines.Length > 0)
            {
                string[] parts = lines[0].Split(',');
                coords[0] = double.Parse(parts[0]);
                coords[1] = double.Parse(parts[1]);
            }
            return coords;
        }

        
    }

    public class Feature
    {
        public int FID { get; set; }
        public object Shape { get; set; }
        public string name { get; set; }
        public string Name_PY { get; set; }
        public string Type { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public string Telephone { get; set; }
        public int classify { get; set; }
        public string X { get; set; }
        public string Y { get; set; }
    }

    public class ConvertedFeature
    {
        public string name { get; set; }
        public int classify { get; set; } // 添加classify属性
        public List<double> value { get; set; }
    }

    public static class StringExtensions
    {
        public static double ToDouble(this string value)
        {
            double result;
            double.TryParse(value, out result);
            return result;
        }
    }       
}













