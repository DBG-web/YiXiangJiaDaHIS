using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    class RESRoot
    {

        /// <summary>
        /// 
        /// </summary>
        public RESData data { get; set; }
        /// <summary>
        /// 请求响应状态标识
        /// </summary>
        public string errorCode { get; set; }
        /// <summary>
        /// 响应提示
        /// </summary>
        public string errorMessage { get; set; }

    }
}
