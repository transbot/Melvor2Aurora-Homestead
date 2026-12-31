using System;
using System.Linq;
using Aurora.Features;

int checks = 0;
void Expect(bool condition, string test)
{
    if (!condition) throw new InvalidOperationException(test);
    checks++;
}

Expect(Words.Normalize("zh-Hant-HK") == "zh_TW", "Traditional Chinese script");
Expect(Words.Normalize("zh_SG") == "zh_CN", "Simplified Chinese region");
Expect(Words.Normalize("pt-BR") == "pt_BR", "Brazilian Portuguese");
Expect(Words.Normalize("pt") == "pt_PT", "Portuguese fallback");
Expect(Words.Normalize("es_MX") == "es_ES", "Spanish fallback");
Expect(Words.Normalize("unknown") == "en_GB", "Unsupported locale");
foreach (var code in Words.Locales)
{
    var copy = new Words(code);
    Expect(copy["title"].Length > 0 && copy["close"].Length > 0, "Missing essential text " + code);
}
Expect(new Words("en-US")["title"] == "Homestead", "English title");
var confirm = new RepairReview();
var prices = new [] { new Charge("a", "Timber", 3), new Charge("b", "Timber", 1) };
Expect(!confirm.Approve([]), "Empty quote");
Expect(!confirm.Approve(prices), "First click can only preview");
Expect(!confirm.Approve([new Charge("a", "Timber", 4)]), "A different set of pens requires review");
Expect(!confirm.Approve(prices), "Different totals");
Expect(confirm.Approve(prices.Reverse()), "Quotes do not depend on iteration order");
Expect(!confirm.Approve(prices), "No replay of confirmation");
confirm.Cancel();
Expect(!confirm.Approve(prices), "Cancel clears permission");
Expect(!confirm.Approve([new Charge("a", "Timber", 3), new Charge("b", "Timber", 2)]), "Price change");
Expect(!confirm.Approve([new Charge("a", "Timber", -1)]), "Invalid quote");
Expect(!confirm.Approve([new Charge("a", "Timber", -1)]), "Invalid amount cannot be confirmed");
Expect(FarmRules.Remaining(60, 1000) == TimeSpan.FromMinutes(1), "Timer units");
Expect(FarmRules.Remaining(-1, 1000) == TimeSpan.Zero, "Expired timer");
Expect(FarmRules.Remaining(long.MaxValue, double.MaxValue) == null, "Unrepresentable timer");
Expect(FarmRules.Clock(0, 250) == "00:00:00", "Zero timer");
Expect(FarmRules.Clock(1, 0) == "—", "Zero interval is not valid for a running clock");
Expect(FarmRules.Clock(1, double.NaN) == "—", "Unknown interval");
Expect(FarmRules.Clock(3600001, 1) == "01:00:01", "Round up to a second");
Expect(FarmRules.Clock(922337203685400L, 1) == "256204778:48:06", "Timer must not overflow on rounded seconds");
Expect(FarmRules.Clock(922337203685477L, 1) == "256204778:48:06", "Never convert rounded seconds back to ticks");
Expect(FarmRules.Clock(long.MaxValue, 10) == "—", "Overflow");
Console.WriteLine($"{checks} assertions passed");
