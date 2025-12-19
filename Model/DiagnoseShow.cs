using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiXiangJiaDaHIS.Model
{
    public class DiagnoseShow
    {

        /// <summary>
        /// 根据诊断类型，为ICD10编码或病生理名称（肝功能不全、肾功能不全）
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 诊断名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 诊断类型，ICD10，STATUS-病/生理
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// 重写Equals方法
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            DiagnoseShow ds = obj as DiagnoseShow;
            if (ds.code == this.code && ds.name == this.name && ds.type == this.type)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
