# 涓栫晫鏃堕挓

涓€涓娇鐢?C# WinForms 缂栧啓鐨?Windows 妗岄潰涓栫晫鏃堕挓銆?
## 鍔熻兘

- 鏄剧ず鏈湴鏃堕棿锛屼互鍙婂寳浜€佷笢浜€佷鸡鏁︺€佺航绾︺€佹礇鏉夌煻鍜屾倝灏兼椂闂?- 娣诲姞鎴栫Щ闄ゅ叾浠栧煄甯?- 鍒囨崲 12 灏忔椂鍒跺拰 24 灏忔椂鍒?- 鑷姩澶勭悊 Windows 鏃跺尯鍜屽浠ゆ椂瑙勫垯

## 浣跨敤

涓嬭浇骞跺弻鍑?`涓栫晫鏃堕挓.exe` 鍗冲彲鍚姩銆傜▼搴忎娇鐢?Windows 鑷甫鐨?.NET Framework锛屼笉闇€瑕佸畨瑁呴澶栦緷璧栥€?
## 婧愮爜

- `WorldClock.cs`锛欳# WinForms 婧愮爜
- `涓栫晫鏃堕挓.exe`锛歐indows 鍙墽琛岀▼搴?
鍙娇鐢?Windows .NET Framework C# 缂栬瘧鍣ㄩ噸鏂扮敓鎴愶細

```powershell
csc.exe /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:涓栫晫鏃堕挓.exe WorldClock.cs
```

