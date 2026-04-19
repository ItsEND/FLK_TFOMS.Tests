using FLK_TFOMS.Tests.Builders;
using MIS.Model.Med;

namespace FLK_TFOMS.TESTS.Builders
{
    public sealed class SluchBuilder
    {
        private readonly Sluch _sluch;

        public SluchBuilder()
        {
            _sluch = new Sluch(
                slid: "SL-001",
                nhistory: "NH-001",
                date_1: new DateTime(2026, 4, 1),
                date_2: new DateTime(2026, 4, 1),
                dsonk: 0,
                summ: 1000m)
            {
                DS1 = "A00.0",
                VERS_SPEC = "V021",
                PRVS = 97,
                PROFIL = 1,
                PROFIL_K = 1,
                P_CEL = "1.3",
                MOP = "1"
            };
        }

        public SluchBuilder WithId(int id)
        {
            _sluch.Id = id;
            return this;
        }

        public SluchBuilder WithSlId(string slId)
        {
            _sluch.SL_ID = slId;
            return this;
        }

        public SluchBuilder WithHistory(string nhistory)
        {
            _sluch.NHISTORY = nhistory;
            return this;
        }

        public SluchBuilder WithDates(DateTime date1, DateTime date2)
        {
            _sluch.DATE_1 = date1;
            _sluch.DATE_2 = date2;
            return this;
        }

        public SluchBuilder WithDs1(string ds1)
        {
            _sluch.DS1 = ds1;
            return this;
        }

        public SluchBuilder WithDsOnk(int dsOnk)
        {
            _sluch.DS_ONK = dsOnk;
            return this;
        }

        public SluchBuilder WithProfil(int? profil, int? profilK = null)
        {
            _sluch.PROFIL = profil;
            _sluch.PROFIL_K = profilK;
            return this;
        }

        public SluchBuilder WithPrvs(int? prvs)
        {
            _sluch.PRVS = prvs;
            return this;
        }

        public SluchBuilder WithPcel(string? pCel)
        {
            _sluch.P_CEL = pCel;
            return this;
        }

        public SluchBuilder WithMop(string? mop)
        {
            _sluch.MOP = mop;
            return this;
        }

        public SluchBuilder WithSum(decimal sum)
        {
            _sluch.SUM_M = sum;
            return this;
        }

        public SluchBuilder AddUsl(UslBuilder builder) => AddUsl(builder.Build());

        public SluchBuilder AddUsl(Usl usl)
        {
            _sluch.Usls.Add(usl);
            usl.Sluch = _sluch;
            usl.SluchId = _sluch.Id;
            return this;
        }

        public SluchBuilder WithKsg(KsgBuilder builder) => WithKsg(builder.Build());

        public SluchBuilder WithKsg(KsgKpg ksg)
        {
            _sluch.KsgKpg = ksg;
            ksg.Sluch = _sluch;
            return this;
        }

        public SluchBuilder WithOnkSl(OnkSlBuilder builder) => WithOnkSl(builder.Build());

        public SluchBuilder WithOnkSl(OnkSl onkSl)
        {
            _sluch.OnkSls = onkSl;
            onkSl.Sluch = _sluch;
            return this;
        }

        public Sluch Build() => _sluch;
    }
}
