using System;
using System.Collections;
using System.Collections.Generic;
using Utils;
namespace WebSE.Mobile
{
    public class InputParMobile()
    {
        public DateTime from { get; set; }
        public DateTime to { get; set; }
        public int limit { get; set; } = 0;
        public int offset { get; set; } = 0;
        public Int64 reference_card { get; set; } = 0;
        public DateTime ToTZ => to.WithoutTimeZone();
        public DateTime FromTZ => from.WithoutTimeZone();
    }

    public class InputParWaresMobile(): InputParMobile
    {
       
        public long code { get; set; }
    }


    public class InputParCardsMobile() : InputParMobile
    {
        public int campaign_id { get; set; } = 0;
        public string code { get; set; }
    }

    public class InputParReceiptMobile() : InputParMobile
    {
        public bool is_all_receipt { get; set; } = false;
        public IEnumerable<int> store_code { get; set; }        
    }

    public class InputParBalance
    {
        public IEnumerable<long> reference_card { get; set; }
    }
    public class InputParClient
    {
        public int code { get; set; }
        public string barcode { get; set; }
    }

}