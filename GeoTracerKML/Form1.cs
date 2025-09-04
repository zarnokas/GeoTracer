using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace GeoTracerKML
{
    public partial class Form1 : Form
    {

        List<String> hop = new List<String>();
        List<String> latitude = new List<String>();
        List<String> longtitude = new List<String>();
        List<String> IPs = new List<String>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            StreamWriter sarasas = new StreamWriter("D:\\google earth.kml");

            sarasas.WriteLine("<?xml version='1.0' encoding='UTF-8'?>");
            sarasas.WriteLine("<kml xmlns='http://earth.google.com/kml/2.0'>");
            sarasas.WriteLine("<Folder><name>Traceroute</name>");
            int x = 0;
            sarasas.WriteLine("<Folder><name>Jumps</name>");
            foreach(String location in hop)
            {                
                sarasas.WriteLine("<Placemark>");
                sarasas.WriteLine("<name>"+"Hop "+(x+1)+"</name>");
                sarasas.WriteLine("<description>" +location+ "</description>");
                sarasas.WriteLine("<Style><IconStyle><Icon><href>http://maps.google.com/mapfiles/kml/pal3/icon31.png</href></Icon></IconStyle></Style>");
                sarasas.WriteLine("<Point><coordinates>"+longtitude[x]+","+latitude[x]+",0</coordinates></Point>");
                sarasas.WriteLine("</Placemark>");
                x = x+1;

            }
            sarasas.WriteLine("</Folder>");
            sarasas.WriteLine("<Folder><name>Connect</name>");
            sarasas.WriteLine("<Placemark><LineString><tessellate>1</tessellate><altitudeMode>clampToGround</altitudeMode><extrude>1</extrude><coordinates>");
            x = 0;
            foreach (String jump in hop)
            {
                sarasas.WriteLine(longtitude[x] + "," + latitude[x] + ",500");
                x = x+1;
            }
            sarasas.WriteLine("</coordinates></LineString></Placemark></Folder></Folder>");
            sarasas.WriteLine("</kml>");
            sarasas.Close();
            MessageBox.Show("KML has been saved!");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            StreamReader route = new StreamReader("D:\\tracer.txt");

            String line;
            while ((line = route.ReadLine()) != null)
            {
                string IP = getIP(line);
                txtFile.AppendText(IP+"\n");
                if (IP == "no IP")
                {
                }
                else
                {
                    IPs.Add(IP);
                }
            }
            route.Close();
            txtFile.AppendText("*********Finished Reading IPs!**********\n");
            MessageBox.Show("Done reading!");
        }

        private void btnWeb_Click(object sender, EventArgs e)
        {
            int count = 0;
            foreach (string check in IPs)
            {
                if (count <= -1) //Modified to fit old tracer files where 2 first IPs are final destination and default getaway
                {
                    count = count + 1;
                }
                else
                {
                    using (var objClient = new System.Net.WebClient())
                    {
                        var strFile = objClient.DownloadString("http://freegeoip.net/xml/" + check);

                        hop.Add(getCount(strFile)+" "+getLoc(strFile));
                        longtitude.Add(getLong(strFile));
                        latitude.Add(getLat(strFile));

                        txtFile.AppendText(getLat(strFile)+" "+getLong(strFile)+" is in: "+getCount(strFile)+" "+getLoc(strFile)+"\n");
                        System.Threading.Thread.Sleep(1000);
                        
                    }
                    count = count + 1;
                }
            }
            MessageBox.Show("Done locating IPs!");
        }

        public static string getIP(string src)
        {
            if (src.Contains("[") && src.Contains("]"))
            {
                int start, end;
                start = src.IndexOf("[", 0)+1;
                end = src.IndexOf("]", 0);
                return src.Substring(start, end - start);
            }
            else
            {
                return "no IP";
            }
        }

        public static string getLat(string src)
        {
            if (src.Contains("<Latitude>") && src.Contains("</Latitude>"))
            {
                int start, end;
                start = src.IndexOf("<Latitude>", 0) + 10;
                end = src.IndexOf("</Latitude>", 0);
                return src.Substring(start, end - start);
            }
            else
            {
                return "";
            }
        }
        public static string getLong(string src)
        {
            if (src.Contains("<Longitude>") && src.Contains("</Longitude>"))
            {
                int start, end;
                start = src.IndexOf("<Longitude>", 0) + 11;
                end = src.IndexOf("</Longitude>", 0);
                return src.Substring(start, end - start);
            }
            else
            {
                return "";
            }
        }
        public static string getLoc(string src)
        {
            if (src.Contains("<City>") && src.Contains("</City>"))
            {
                int start, end;
                start = src.IndexOf("<City>", 0) + 6;
                end = src.IndexOf("</City>", 0);
                return src.Substring(start, end - start);
            }
            else
            {
                return "";
            }
        }
        public static string getCount(string src)
        {
            if (src.Contains("<CountryName>") && src.Contains("</CountryName>"))
            {
                int start, end;
                start = src.IndexOf("<CountryName>", 0) + 13;
                end = src.IndexOf("</CountryName>", 0);
                return src.Substring(start, end - start);
            }
            else
            {
                return "";
            }
        }

        
 
    }
}
