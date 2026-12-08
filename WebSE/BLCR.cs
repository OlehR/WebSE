using BRB5.Model;
using Microsoft.AspNetCore.Mvc;
using ModelMID;
using ModelMID.DB;
using UtilNetwork;
using Utils;

namespace WebSE
{
    public partial class BL
    {
        public Result<MidData> LoadData(ModelMID.InLoadData pLD)
        {
            try
            {
                LibApiDCT.LoadData.Init(Startup.Configuration);
                var res = LibApiDCT.LoadData.LoadMID(pLD);
                return res;
            }
            catch (Exception e)
            {
                return new Result<MidData>(e);
            }

        }

        public string BuldMID()
        {
            LibApiDCT.LoadData.Init(Startup.Configuration);
            var WP = msSQL.GetWorkPlaces();
            Task.Run(() => LibApiDCT.LoadData.BildMID(WP));
            Task.Run(() => CoffeeMachine.SendAsync(DateTime.Now.AddDays(-1)));
            Task.Run(async () => { await VisitingSC.RequestAsync(); });
            return string.Join(",", WP); ;
        }
        public Result SetPhoneNumber(SetPhone pSPN)
        {
            var body = SoapTo1C.GenBody("SetPhoneNumber", [ new("CardId",pSPN.CodeClient.ToString()),new("NumTel", pSPN.Phone), new ("User", pSPN.UserBarCode??""),
                                                            new("ShopId", pSPN.CodeWarehouse.ToString()), new("CheckoutId", pSPN.IdWorkPlace.ToString()),new("DateOper", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")) ]);
            var res = SoapTo1C.RequestAsync(Global.Server1C, body, 100000, "text/xml", "Администратор:0000").Result;
            Result Res = new(res.State, res.Data);
            FileLogger.WriteLogMessage($"CreateCustomerCard Contact=>{pSPN.ToJson()} Res={res.ToJson()} ");
            return Res;
        }
        public Result SetWeightReceipt(IEnumerable<WeightReceipt> pWR)
        {
            try
            {
                bool r = msSQL.SetWeightReceipt(pWR);
                return new Result(r ? 0 : 1, r ? "Weight receipt saved successfully." : "Error save Weight receipt ");
            }
            catch (Exception e)
            {
                return new Result(e);
            }
        }

        public async Task<Result> SendLogRROAsync(LogRRO pL)
        {
            try
            {
                var Res = Pg.SaveLogRRO(pL);
                if (pL.TypeOperation == eTypeOperation.MoneyIn && pL.SUM < 0)
                    return await SendMoney1C(pL);
                return new(Res);
            }
            catch (Exception e)
            {
                return new Result(e);
            }
        }
        public async Task<Result> SendMoney1C(LogRRO pL)
        {
                var data = new { TypeDoc = pL.TypeOperation, Id = $"{pL.CodePeriod}-{pL.IdWorkplace}-{pL.Id}", Sum = -pL.SUM, pL.IdWorkplace, pL.UserCreate };
                string Data = System.Text.Json.JsonSerializer.Serialize(data);
                var body = SoapTo1C.GenBody("CreateDocument", [new Parameters("JsonStr", Data.GetBase64())]);
                return await SoapTo1C.RequestAsync(Url1C, body, 10000, "text/xml", "Администратор:0000");
        }
    }
}
