using System.Collections.ObjectModel;

namespace PhoneLinkSmsApp.Models;

/// <summary>마법사 4단계가 공유하는 발송 상태</summary>
public sealed class SendSession
{
    public string? SourceFile { get; set; }
    public ObservableCollection<Recipient> Recipients { get; } = [];
    public string Message { get; set; } = "";
    public string? ImagePath { get; set; }

    /// <summary>테스트 발송에 성공한 문구·이미지 조합. 내용이 바뀌면 테스트를 다시 해야 한다.</summary>
    public string? TestPassedFor { get; set; }
    public string ContentSignature => $"{Message}\u0001{ImagePath}";
    public bool TestPassed => TestPassedFor == ContentSignature;

    public IEnumerable<Recipient> Targets => Recipients.Where(r => r.Include && r.CanSend);

    /// <summary>발송 목록에서 몇 번째(1부터)부터 보낼지. 앞 번호는 건너뛴다. 순번은 전체 목록 기준 그대로 유지.</summary>
    public int StartIndex { get; set; } = 1;

    /// <summary>이번에 실제로 보낼 사람 (StartIndex번부터)</summary>
    public IEnumerable<Recipient> SendTargets => Targets.Skip(Math.Max(0, StartIndex - 1));
}
