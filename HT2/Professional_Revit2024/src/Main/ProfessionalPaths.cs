using System;
using System.IO;
namespace HT2 {
 internal static class ProfessionalPaths {
   internal static string Data {
     get {
       string home=Environment.GetEnvironmentVariable("HT2_PRO_TEST_HOME");
       if(!string.IsNullOrWhiteSpace(home)&&Path.IsPathRooted(home)&&File.Exists(Path.Combine(home,"HT2_TEST_ROOT.txt")))return home;
       return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"HT2","Professional");
     }
   }
   internal static string Family(string file,bool nested){
     if(Path.GetFileName(file)!=file)throw new ArgumentException("Tên family không hợp lệ.");
     var root=Path.GetDirectoryName(typeof(ProfessionalPaths).Assembly.Location);
     string shipped=Path.Combine(nested?Path.Combine(root,"Family"):root,file);
     if(File.Exists(shipped))return shipped;
#if R22
     const string year="2022";
#else
     const string year="2024";
#endif
     string cache=Path.Combine(Data,year,"Families");
     Directory.CreateDirectory(cache);
     return Path.Combine(cache,file);
   }
 }
}
