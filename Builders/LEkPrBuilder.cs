using MIS.Model.Med;
using MIS.Model.Med.ValueObjects;
using System;

namespace FLK_TFOMS.Tests.Builders;

public sealed class LEkPrBuilder
{
    private readonly LEkPr _lEkPr;

    public LEkPrBuilder()
    {
        _lEkPr = new LEkPr
        {
            Id = 0,
            REGNUM = "REG-001",
            CODE_SH = "SH-001",
            REGNUM_DOP = null,
            date_injs = null,
            OnkUslId = 0
        };
    }

    public LEkPrBuilder WithId(int id)
    {
        _lEkPr.Id = id;
        return this;
    }

    public LEkPrBuilder WithRegNum(string? regNum)
    {
        _lEkPr.REGNUM = regNum;
        return this;
    }

    public LEkPrBuilder WithCodeSh(string? codeSh)
    {
        _lEkPr.CODE_SH = codeSh;
        return this;
    }

    public LEkPrBuilder WithRegNumDop(string? regNumDop)
    {
        _lEkPr.REGNUM_DOP = regNumDop;
        return this;
    }

    public LEkPrBuilder WithDateInjs(params DateTime[]? dateInjs)
    {
        _lEkPr.date_injs = dateInjs;
        return this;
    }

    public LEkPrBuilder WithOnkUslId(int onkUslId)
    {
        _lEkPr.OnkUslId = onkUslId;
        return this;
    }

    public LEkPrBuilder WithOnkUsl(OnkUsl onkUsl)
    {
        _lEkPr.OnkUsl = onkUsl;
        _lEkPr.OnkUslId = onkUsl.Id;
        onkUsl.LEkPrs.Add(_lEkPr);
        return this;
    }

    public LEkPrBuilder BuildSelf(Action<LEkPr> setup)
    {
        setup(_lEkPr);
        return this;
    }

    public LEkPr Build() => _lEkPr;
}