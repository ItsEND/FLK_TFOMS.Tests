using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Med;
using MIS.Model.Med.ValueObjects;

namespace FLK_TFOMS.Tests.Builders;

public sealed class OnkSlBuilder
{
    private readonly OnkSl _onkSl;

    public OnkSlBuilder()
    {
        _onkSl = new OnkSl(ds1t: 1)
        {
            STAD = 2,
            ONK_T = 1,
            ONK_N = 0,
            ONK_M = 0,
            MTSTZ = 0,
            SOD = 10m,
            K_FR = 1,
            WEI = 70m,
            HEI = 170,
            BSA = 1.8m
        };
    }

    public OnkSlBuilder WithId(int id)
    {
        _onkSl.Id = id;
        return this;
    }

    public OnkSlBuilder WithDs1T(int ds1T)
    {
        _onkSl.DS1_T = ds1T;
        return this;
    }

    public OnkSlBuilder WithStad(int? stad)
    {
        _onkSl.STAD = stad;
        return this;
    }

    public OnkSlBuilder WithOnkT(int? onkT)
    {
        _onkSl.ONK_T = onkT;
        return this;
    }

    public OnkSlBuilder WithOnkN(int? onkN)
    {
        _onkSl.ONK_N = onkN;
        return this;
    }

    public OnkSlBuilder WithOnkM(int? onkM)
    {
        _onkSl.ONK_M = onkM;
        return this;
    }

    public OnkSlBuilder WithMtstz(int? mtstz)
    {
        _onkSl.MTSTZ = mtstz;
        return this;
    }

    public OnkSlBuilder WithAnthropometry(decimal? wei, int? hei, decimal? bsa)
    {
        _onkSl.WEI = wei;
        _onkSl.HEI = hei;
        _onkSl.BSA = bsa;
        return this;
    }

    public OnkSlBuilder WithSod(decimal? sod)
    {
        _onkSl.SOD = sod;
        return this;
    }

    public OnkSlBuilder WithKFr(int? kFr)
    {
        _onkSl.K_FR = kFr;
        return this;
    }

    public OnkSlBuilder WithSluch(Sluch sluch)
    {
        _onkSl.Sluch = sluch;
        sluch.OnkSls = _onkSl;
        return this;
    }

    public OnkSlBuilder WithBdiags(params Bdiag[] bdiags)
    {
        _onkSl.Bdiags = bdiags is { Length: > 0 }
            ? [.. bdiags]
            : null;

        return this;
    }

    public OnkSlBuilder AddBdiag(BdiagBuilder builder) => AddBdiag(builder.Build());

    public OnkSlBuilder AddBdiag(Bdiag bdiag)
    {
        var items = _onkSl.Bdiags ?? [];
        items.Add(bdiag);
        _onkSl.Bdiags = items;
        return this;
    }

    public OnkSlBuilder WithBprots(params Bprot[] bprots)
    {
        _onkSl.Bprots = bprots is { Length: > 0 } ? [.. bprots] : null;
        return this;
    }

    public OnkSlBuilder AddOnkUsl(OnkUslBuilder builder) => AddOnkUsl(builder.Build());

    public OnkSlBuilder AddOnkUsl(OnkUsl onkUsl)
    {
        _onkSl.OnkUsls.Add(onkUsl);
        onkUsl.OnkSl = _onkSl;
        onkUsl.OnkSlId = _onkSl.Id;
        return this;
    }

    public OnkSlBuilder AddBDiag(BDiagBuilder builder) => AddBDiag(builder.Build());

    public OnkSlBuilder AddBDiag(BDiag bDiag)
    {
        _onkSl.BDiags.Add(bDiag);
        return this;
    }

    public OnkSlBuilder AddBProt(BProt bProt)
    {
        _onkSl.BProts.Add(bProt);
        return this;
    }

    public OnkSlBuilder BuildSelf(Action<OnkSl> setup)
    {
        setup(_onkSl);
        return this;
    }

    public OnkSl Build() => _onkSl;
}
