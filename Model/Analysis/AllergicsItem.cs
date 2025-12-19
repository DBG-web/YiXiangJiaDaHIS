using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class AllergicsItem
    {

        /// <summary>
        /// 过敏编码，当type为分类时，此为分类编码，当type为成分或医院药品编码时，同理
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 过敏名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 过敏类型,CLASSIFY-药品分类、COMPOSITION-药品成分、HIS_MEDICINE-医院药品编码
        /// </summary>
        public string type { get; set; }

    }
}
