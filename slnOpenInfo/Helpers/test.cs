using OpenData.Helpers;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Helpers
{
    public class test
    {
        public void ss(string sRpt_Name)
        {
            sRpt_Name = "Student_01";
            string sClass_Name = "cls_" + sRpt_Name;
            SelectModel cls_Select_Model = new SelectModel();
            cls_Select_Model.Form = Activator.CreateInstance(Type.GetType(
                                             string.Format("OpenData.Models.{0}", sClass_Name)))
                                             as StaticsForm;

            FileExport clsExport = new FileExport();

            //clsExport.fun_Excel_for_GemBox(cls_Select_Model
            //                                         , sSample_File_Path + sMain_Name + ".xlsx"
            //                                         , sComplete_File_Path
            //                                         , sMain_Name + ".csv"
            //                                         , sSheet_Name
            //                                         , sRpt_Name);



        }

        public void Get_Data(string[] sYear
                                               , string[] sUniversity_Kind
                                               , string[] sUniversity_Type
                                               , string[] sUniversity_ID
                                               , string[] sDepartment_Name
                                               , string[] sGrade_ID
                                               , string[] sSystem_ID
                                               , string[] sDiscipline_ID
                                               , string[] sEdu_Type_ID
                                               , string[] sStu17_Reg_Type
                                               , string[] sStu17_Static_DNS
                                               , string[] sStu17_System_Name
                                               , string sRpt_Name
                                               
                                               , int iCur_Page
                                               , int iPage_Size)
        {
           // cls_Select_Model.BaseForm = await Task.Run(() => cls_Select_Model.Form.Data_Filter(iPage_Size, iCur_Page, sYear, sUniversity_ID, sDepartment_Name));

        }
    }
}