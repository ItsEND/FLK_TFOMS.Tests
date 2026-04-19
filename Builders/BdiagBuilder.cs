using MIS.Model.Med;
using MIS.Model.Med.ValueObjects;

namespace FLK_TFOMS.TESTS.Builders;

public sealed class BdiagBuilder
{
    private readonly Bdiag _bdiag;

    public BdiagBuilder()
    {
        _bdiag = new Bdiag
        {
            DIAG_DATE = new DateTime(2026, 4, 1),
            DIAG_TIP = 1,
            DIAG_CODE = 1,
            DIAG_RSLT = null,
            REC_RSLT = null
        };
    }

    public BdiagBuilder WithDiagDate(DateTime diagDate)
    {
        _bdiag.DIAG_DATE = diagDate;
        return this;
    }

    public BdiagBuilder WithDiagTip(int diagTip)
    {
        _bdiag.DIAG_TIP = diagTip;
        return this;
    }

    public BdiagBuilder WithDiagCode(int diagCode)
    {
        _bdiag.DIAG_CODE = diagCode;
        return this;
    }

    public BdiagBuilder WithDiagRslt(int? diagRslt)
    {
        _bdiag.DIAG_RSLT = diagRslt;
        return this;
    }

    public BdiagBuilder WithRecRslt(int? recRslt)
    {
        _bdiag.REC_RSLT = recRslt;
        return this;
    }

    public BdiagBuilder BuildSelf(Action<Bdiag> setup)
    {
        setup(_bdiag);
        return this;
    }

    public Bdiag Build() => _bdiag;
}
public sealed class BDiagBuilder
{
    private readonly BDiag _bDiag;

    public BDiagBuilder()
    {
        _bDiag = new BDiag
        {
            DIAG_DATE = new DateTime(2026, 4, 1),
            DIAG_TIP = 1,
            DIAG_CODE = 1,
            DIAG_RSLT = null,
            REC_RSLT = null
        };
    }

    public BDiagBuilder WithDiagDate(DateTime diagDate)
    {
        _bDiag.DIAG_DATE = diagDate;
        return this;
    }

    public BDiagBuilder WithDiagTip(int diagTip)
    {
        _bDiag.DIAG_TIP = diagTip;
        return this;
    }

    public BDiagBuilder WithDiagCode(int diagCode)
    {
        _bDiag.DIAG_CODE = diagCode;
        return this;
    }

    public BDiagBuilder WithDiagRslt(int? diagRslt)
    {
        _bDiag.DIAG_RSLT = diagRslt;
        return this;
    }

    public BDiagBuilder WithRecRslt(int? recRslt)
    {
        _bDiag.REC_RSLT = recRslt;
        return this;
    }

    public BDiagBuilder BuildSelf(Action<BDiag> setup)
    {
        setup(_bDiag);
        return this;
    }

    public BDiag Build() => _bDiag;
}