using System;
using System.IO;
using System.Linq;
using System.Management;

namespace GenHash
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //vérifie les arguments pour le tag de groupe
            string grouptag;
            if (args.Length > 0)
            {
                Console.WriteLine("Group Tag specified: " + args[0]);
                grouptag = args[0];
            }
            else
            {
                Console.WriteLine("No Group Tag specified, using default: ILAPSTD");
                grouptag = "ILAPSTD";
            }


            Console.WriteLine("Generating Hardware Hash for Autopilot Enrollment\n");
            var serial = "";
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS");
                foreach (var bios in searcher.Get().Cast<ManagementObject>())
                {
                    if (bios["SerialNumber"] != null)
                    {
                        serial = bios["SerialNumber"].ToString();
                    }
                    Console.WriteLine(serial);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Unable to read serial number : " + e.Message);
                return;
            }
            if(serial == "")
            {
                Console.WriteLine("Serial number is empty, exiting");
                return;
            }


            var hash = "";
            try
            {
                var searcherb = new ManagementObjectSearcher("root/cimv2/mdm/dmmap", "SELECT * FROM MDM_DevDetail_Ext01 where InstanceID='Ext' AND ParentID='./DevDetail'");
                foreach (var hard in searcherb.Get().Cast<ManagementObject>())
                {
                    hash = hard["DeviceHardwareData"].ToString();
                    Console.WriteLine(hash);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Unable to read Hardware Hash : " + e.Message);
                return;
            }
            if (hash == "")
            {
                Console.WriteLine("Hardware Hash is empty, exiting");
                return;
            }

            var header = "\"Device Serial Number\",\"Windows Product ID\",\"Hardware Hash\",\"Group Tag\",\"Assigned User\"";
            var line = string.Format("\"{0}\",,\"{1}\",\"{2}\",", serial, hash, grouptag);
            try
            {
                using (var writer = File.CreateText(".\\hash-" + serial + ".csv"))
                {
                    writer.WriteLine(header);
                    writer.WriteLine(line);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Unable to write csv file : " + e.Message);
                return;
            }
            Console.WriteLine("\nSuccess");
        }
    }
}
