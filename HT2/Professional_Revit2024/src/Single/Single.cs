using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
namespace HT2 {
 public sealed class Professional:IExternalApplication {
  readonly Stack<IExternalApplication> active=new Stack<IExternalApplication>();
  public Result OnStartup(UIControlledApplication ui){
   try{
    foreach(var child in new IExternalApplication[]{new HT2.Revit.App(),new HT2.DoiLevel.App(),new HT2.DimMEP.App(),new HT2.BoLenh.App()}){
     if(child.OnStartup(ui)!=Result.Succeeded)throw new InvalidOperationException(child.GetType().FullName);
     active.Push(child);
    }
    return Result.Succeeded;
   }catch{OnShutdown(ui);throw;}
  }
  public Result OnShutdown(UIControlledApplication ui){
   Result result=Result.Succeeded;
   while(active.Count>0)try{if(active.Pop().OnShutdown(ui)!=Result.Succeeded)result=Result.Failed;}catch(Exception e){System.Diagnostics.Trace.WriteLine(e);result=Result.Failed;}
   return result;
  }
 }
}
