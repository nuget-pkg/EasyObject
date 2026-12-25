using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Universal;
using Zx;
using static Zx.Env;
using System.Threading.Tasks;
using Core;



#if USE_SPECTRE_CONSOLE
using Spectre.Console;
// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
// ReSharper disable EmptyStatement
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable ForCanBeConvertedToForeach
// ReSharper disable All
#endif

// ReSharper disable InconsistentNaming
// ReSharper disable EmptyGeneralCatchClause
// ReSharper disable once CheckNamespace
namespace Global;
#if MINIMAL
using EasyObjectType = MiniEasyObjectType;
using EasyObjectConverter = MiniEasyObjectConverter;
using EasyObject = MiniEasyObject;
using EasyObjectEditor = MiniEasyObjectEditor;
#endif
#if MINIMAL
public enum MiniEasyObjectType
#else
public enum EasyObjectType
#endif
{
    @string,
    @number,
    @boolean,
    @object,
    @array,
    @null
}
#if MINIMAL
public class MiniEasyObject :
#else
public class
    EasyObject :
#endif
    DynamicObject,
    IExposeInternalObject,
    IExportToPlainObject,
    IImportFromPlainObject,
    IExportToCommonJson,
    IImportFromCommonJson
{
    public object? RealData /*= null*/;
    public static bool ____InternalDebugOutput____ = false;
    public static bool EmojiCompatibleEnvironment = true; /**/
#if true
#if USE_PARLOT
    public static readonly IParseJson DefaultJsonParser = new Global.ParlotJsonHandler();
#else
    public static readonly IParseJson DefaultJsonParser = new CSharpLispLanguageHandler(true);
#endif
#else
    public static readonly IParseJson DefaultJsonParser = new NewtonsoftJsonHandler();
#endif
    public static IParseJson? JsonParser /*= null*/;
    public static bool DebugOutput /*= false*/;
    public static bool ShowDetail = true;
    public static bool ForceAscii /*= false*/;
    public static bool UseAnsiConsole /*= false*/;
    public static Action<string>? EchoRedirector = null;
    public static Action<string>? LogRedirector = null;
#if USE_SPECTRE_CONSOLE
    public static EasyConsole StandardOutput;
    public static EasyConsole StandardError;
#endif
    public const bool SHOW_LINE_NUMBER_DEFAUTLT = true;
    public static bool ShowLineNumbers = SHOW_LINE_NUMBER_DEFAUTLT;
#if MINIMAL
    static MiniEasyObject()
#else
    static EasyObject()
#endif
    {
        ClearSettings();
#if USE_SPECTRE_CONSOLE
        StandardOutput = new EasyConsole(Console.Out);
        StandardError = new EasyConsole(Console.Error);
#endif
    }
    public static void ClearSettings()
    {
        JsonParser = DefaultJsonParser;
        DebugOutput = false;
        ShowDetail = false;
        ForceAscii = false;
        UseAnsiConsole = false;
        ShowLineNumbers = SHOW_LINE_NUMBER_DEFAUTLT;
        SetupConsoleEncoding(Encoding.UTF8);
    }
    public static void SetupConsoleEncoding(Encoding? encoding = null)
    {
        encoding ??= Encoding.UTF8;
        try
        {
            Console.OutputEncoding = encoding;
            Console.InputEncoding = encoding;
            Console.SetError(
                new StreamWriter(
                    Console.OpenStandardError(), encoding)
                {
                    AutoFlush = true
                });
#if USE_SPECTRE_CONSOLE
            StandardOutput = new EasyConsole(Console.Out);
            StandardError = new EasyConsole(Console.Error);
#endif
            Console.Error.WriteLine();
            Console.Error.WriteLine($"✅❝▶▶▶CONSOLE ENCODING SET TO {encoding.WebName}▶▶▶❞✅");
        }
        catch
        {
            // Ignore exceptions related to console encoding
        }
    }
#if MINIMAL
    public MiniEasyObject()
#else
    public EasyObject()
#endif
    {
        RealData = null;
    }
#if MINIMAL
    public MiniEasyObject(object? x)
#else
    public EasyObject(object? x)
#endif
    {
        RealData = new PlainObjectConverter(JsonParser, false,
            new EasyObjectConverter()).Parse(x, true);
    }
    public dynamic Dynamic => this;
    public override string ToString()
    {
        return ToPrintable();
    }
    public string ToPrintable(bool compact = false, uint maxDepth = 0, bool removeSurrogatePair = false)
    {
        return ToPrintable(this, compact: compact, maxDepth: maxDepth,
            removeSurrogatePair: removeSurrogatePair);
    }
    public static EasyObject Nil => new();
    public static EasyObject Null => new();
    public static EasyObject EmptyArray => new(new List<EasyObject>());
    public static EasyObject EmptyObject => new(new Dictionary<string, EasyObject>());
    public static EasyObject NewArray(params object?[] args)
    {
        var result = EmptyArray;
        for (var i = 0; i < args.Length; i++) result.Add(FromObject(args[i]));
        return result;
    }
    public static EasyObject NewObject(params object?[] args)
    {
        if (args.Length % 2 != 0) throw new ArgumentException("EasyObject.NewObject() requires even number arguments");
        var result = EmptyObject;
        for (var i = 0; i < args.Length; i += 2)
        {
            var key = args[i];
            if (key == null) continue;
            var keyString = key.ToString();
            if (keyString == null) continue;
            result.Add(keyString, FromObject(args[i + 1]));
        }
        return result;
    }
    public static EasyObjectType @string => EasyObjectType.@string;
    public static EasyObjectType @boolean => EasyObjectType.@boolean;
    public static EasyObjectType @object => EasyObjectType.@object;
    public static EasyObjectType @array => EasyObjectType.@array;
    public static EasyObjectType @null => EasyObjectType.@null;
    public bool IsString => TypeValue == EasyObjectType.@string;
    public bool IsNumber => TypeValue == EasyObjectType.@number;
    public bool IsBoolean => TypeValue == EasyObjectType.@boolean;
    public bool IsObject => TypeValue == EasyObjectType.@object;
    public bool IsArray => TypeValue == EasyObjectType.@array;
    public bool IsNull => TypeValue == EasyObjectType.@null;
    private static object? ExposeInternalObjectHelper(object? x)
    {
        while (x is EasyObject) x = ((EasyObject)x).RealData;
        return x;
    }
    private static EasyObject WrapInternal(object? x)
    {
        if (x is EasyObject) return (x as EasyObject)!;
        return new EasyObject(x);
    }
    public object? ExposeInternalObject()
    {
        return ExposeInternalObjectHelper(this);
    }
    public EasyObjectType TypeValue
    {
        get
        {
            var obj = ExposeInternalObjectHelper(this);
            if (obj == null) return EasyObjectType.@null;
            switch (Type.GetTypeCode(obj.GetType()))
            {
                case TypeCode.Boolean:
                    return EasyObjectType.@boolean;
                case TypeCode.String:
                case TypeCode.Char:
                case TypeCode.DateTime:
                    return EasyObjectType.@string;
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                case TypeCode.SByte:
                case TypeCode.Byte:
                    return EasyObjectType.@number;
                case TypeCode.Object:
                    return obj is List<EasyObject> ? EasyObjectType.@array : EasyObjectType.@object;
                case TypeCode.DBNull:
                case TypeCode.Empty:
                default:
                    if (obj is TimeSpan || obj is Guid) return @string;
                    return EasyObjectType.@null;
            }
        }
    }
    public string TypeName => $"@{TypeValue.ToString()}";
    public List<EasyObject>? RealList => RealData as List<EasyObject>;
    public Dictionary<string, EasyObject>? RealDictionary => RealData as Dictionary<string, EasyObject>;
    public int Count
    {
        get
        {
            if (RealList != null) return RealList.Count;
            if (RealDictionary != null) return RealDictionary.Count;
            return 0;
        }
    }
    public List<string> Keys
    {
        get
        {
            var keys = new List<string>();
            if (RealDictionary == null) return keys;
            foreach (var key in RealDictionary.Keys) keys.Add(key);
            return keys;
        }
    }
    public bool ContainsKey(string name)
    {
        if (RealDictionary == null) return false;
        return RealDictionary.ContainsKey(name);
    }
    public EasyObject Add(object? x)
    {
        if (RealList == null) RealData = new List<EasyObject>();
        var eo = x is EasyObject ? (x as EasyObject)! : new EasyObject(x);
        RealList!.Add(eo);
        return this;
    }
    public EasyObject Add(string key, object? x)
    {
        if (RealDictionary == null) RealData = new Dictionary<string, EasyObject>();
        var eo = x is EasyObject ? (x as EasyObject)! : new EasyObject(x);
        RealDictionary!.Add(key, eo);
        return this;
    }
    public override bool TryGetMember(
        GetMemberBinder binder, out object result)
    {
        result = Null;
        var name = binder.Name;
        if (RealList != null)
        {
            var assoc = TryAssoc(name);
            result = assoc;
        }
        if (RealDictionary == null) return true;
        EasyObject? eo;
        RealDictionary.TryGetValue(name, out eo);
        if (eo == null) eo = Null;
        result = eo;
        return true;
    }
    public override bool TrySetMember(
        SetMemberBinder binder, object? value)
    {
        value = ExposeInternalObjectHelper(value);
        if (RealDictionary == null) RealData = new Dictionary<string, EasyObject>();
        var name = binder.Name;
        RealDictionary![name] = WrapInternal(value);
        return true;
    }
    public override bool TryGetIndex(GetIndexBinder binder, object[] indexes, out object result)
    {
        result = Null;
        var idx = indexes[0];
        if (idx is int)
        {
            var pos = (int)indexes[0];
            if (RealList == null)
            {
                result = WrapInternal(null);
                return true;
            }
            if (RealList.Count < pos + 1)
            {
                result = WrapInternal(null);
                return true;
            }
            result = WrapInternal(RealList[pos]);
            return true;
        }
        if (RealList != null)
        {
            var assoc = TryAssoc((string)idx);
            result = assoc;
        }
        if (RealDictionary == null)
        {
            result = Null;
            return true;
        }
        EasyObject? eo;
        RealDictionary.TryGetValue((string)idx, out eo);
        if (eo == null) eo = Null;
        result = eo;
        return true;
    }
    public override bool TrySetIndex(SetIndexBinder binder, object[] indexes, object? value)
    {
        if (value is EasyObject) value = ((EasyObject)value).RealData;
        var idx = indexes[0];
        if (idx is int)
        {
            var pos = (int)indexes[0];
            if (pos < 0) throw new ArgumentException("index is below 0");
            if (RealList == null) RealData = new List<EasyObject>();
            while (RealList!.Count < pos + 1) RealList.Add(Null);
            RealList[pos] = WrapInternal(value);
            return true;
        }
        if (RealDictionary == null) RealData = new Dictionary<string, EasyObject>();
        var name = (string)indexes[0];
        RealDictionary![name] = WrapInternal(value);
        return true;
    }
    public override bool TryConvert(ConvertBinder binder, out object? result)
    {
        if (binder.Type == typeof(IEnumerable))
        {
            if (RealList != null)
            {
                var ie1 = RealList.Select(x => x);
                result = ie1;
                return true;
            }
            if (RealDictionary != null)
            {
                var ie2 = RealDictionary.Select(x => x);
                result = ie2;
                return true;
            }
            result = new List<EasyObject>().Select(x => x);
            return true;
        }
        result = Convert.ChangeType(RealData, binder.Type);
        return true;
    }
    public static EasyObject FromObject(object? obj, bool ignoreErrors = false)
    {
        if (!ignoreErrors) return new EasyObject(obj);
        try
        {
            return new EasyObject(obj);
        }
        catch (Exception)
        {
            return new EasyObject(null);
        }
    }
    public static EasyObject FromJson(string? json, bool ignoreErrors = false)
    {
        if (json == null) return Null;
        if (json.StartsWith("#!"))
        {
            var lines = TextToLines(json);
            lines = lines.Skip(1).ToList();
            json = string.Join("\n", lines);
        }
        if (!ignoreErrors) return new EasyObject(JsonParser!.ParseJson(json));
        try
        {
            return new EasyObject(JsonParser!.ParseJson(json));
        }
        catch (Exception)
        {
            return new EasyObject(null);
        }
    }
    public static List<EasyObject> FromJsonList(string? json, bool ignoreErrors = false)
    {
        if (json == null) return new List<EasyObject>();
        if (json.StartsWith("#!"))
        {
            var lines = TextToLines(json);
            lines = lines.Skip(1).ToList();
            json = string.Join("\n", lines);
        }
        List<EasyObject> result = new List<EasyObject>();
        if (!ignoreErrors)
        {
            var seq = JsonParser!.ParseJsonSequence(json);
            for (int i = 0; i < seq.Length; i++)
            {
                result.Add(new EasyObject(seq[i]));
            }
            return result;
        }
        try
        {
            var seq = JsonParser!.ParseJsonSequence(json);
            for (int i = 0; i < seq.Length; i++)
            {
                result.Add(new EasyObject(seq[i]));
            }
            return result;
        }
        catch (Exception)
        {
            return new List<EasyObject>();
        }
    }
    public static EasyObject FromFile(string path, bool ignoreErrors = false)
    {
        return FromJson(File.ReadAllText(path), ignoreErrors);
    }
    public static EasyObject FromCommand(string cmd, bool ignoreErrors = false)
    {
        var json = fetch(cmd, ignoreErrors);
        return FromJson(json, ignoreErrors);
    }
    private static async Task<string> fetchAsync(string s, bool ignoreErrors = false)
    {
        if (!ignoreErrors)
        {
            return await s;
        }
        try
        {
            return await s;
        }
        catch (Exception)
        {
            return "";
        }
    }

    private static string fetch(string s, bool ignoreErrors = false)
    {
        var task = fetchAsync(s, ignoreErrors: ignoreErrors);
        task.Wait();
        return task.Result;
    }

    public static string? Utf8StringFromUrl(string url)
    {
#pragma warning disable SYSLIB0014
        var request = WebRequest.Create(url) as HttpWebRequest;
#pragma warning restore SYSLIB0014
        var response = (HttpWebResponse)request!.GetResponse();
        //WebHeaderCollection header = response.Headers;
        var respStream = response.GetResponseStream();
        if (respStream == null) return null;
        using (var reader = new StreamReader(respStream, Encoding.UTF8))
        {
            return reader.ReadToEnd();
        }
    }
    public void InjectToFile(
        string path,
        bool indent = false,
        bool sortKeys = false,
        bool keyAsSymbol = false,
        bool removeSurrogatePair = false
    )
    {
        var json = ToJson(indent, sortKeys, keyAsSymbol);
        EasyTextEmbedder.InjectEmbeddedText(path, json);
    }
    public static EasyObject ExtractFromFile(string pathOrUrl, bool ignoreErrors = false)
    {
        var json = EasyTextEmbedder.ExtractEmbeddedText(pathOrUrl) ?? "null";
        return FromJson(json, ignoreErrors);
    }
    private static List<string>? _FindFirstMatch(string s, params string[] patterns)
    {
        foreach (var pattern in patterns)
        {
            var r = new Regex(pattern);
            var m = r.Match(s);
            if (m.Success)
            {
                List<string> groups = [];
                for (var i = 0; i < m.Groups.Count; i++) groups.Add(m.Groups[i].Value);
                return groups;
            }
        }
        return null;
    }
    public static EasyObject FromUrl(string url, bool ignoreErrors = false)
    {
        var m = _FindFirstMatch(
            url,
            @"^(https://github[.]com/[^/]+/[^/]+/)blob(/.+)$",
            @"^(https://gitlab[.]com/nuget-tools/nuget-assets/-/)blob(/.+)$"
        );
        if (m != null) url = m[1] + "raw" + m[2];
        if (!ignoreErrors)
        {
            var json = Utf8StringFromUrl(url);
            return FromJson(json, ignoreErrors);
        }
        try
        {
            var json = Utf8StringFromUrl(url);
            return FromJson(json, ignoreErrors);
        }
        catch (Exception)
        {
            return new EasyObject(null);
        }
    }
    public dynamic? ToObject(bool asDynamicObject = false)
    {
        if (asDynamicObject) return ExportToDynamicObject();
        return ExportToPlainObject();
    }
    public string ToJson(bool indent = false, bool sortKeys = false, bool keyAsSymbol = false,
        bool removeSurrogatePair = false)
    {
        var poc = new PlainObjectConverter(JsonParser, ForceAscii);
        return poc.Stringify(RealData, indent, sortKeys, keyAsSymbol,
            removeSurrogatePair);
    }
    public static string ToPrintable(object? x, string? title = null, bool compact = false, uint maxDepth = 0,
        bool removeSurrogatePair = false)
    {
        var poc = new PlainObjectConverter(JsonParser, ForceAscii);
        if (maxDepth != 0) x = FromObject(x).Clone(maxDepth, always: false);
        var printable = poc.ToPrintable(ShowDetail, x, title, compact,
            removeSurrogatePair);
        return printable;
    }
    public static string MarkupSafeString(string str)
    {
#if USE_SPECTRE_CONSOLE
        return Markup.Escape(str);
#else
        return str;
#endif
    }
    private static string? _DecorateTitle(string? title)
    {
        if (title == null) return null;
        if (!EmojiCompatibleEnvironment)
        {
            ////title = UniversalTransformer.ReplaceSurrogatePair(title, replaceSurrogate: "@");
            return title;
        }
        ////if (!UseAnsiConsole) title = title.Replace("⁅markup⁆", "");
        if (!title.Contains("⁅markup⁆")
            && !title.Contains("▶▶▶ REACHED ")
            && !title.Contains("⁅🌐DUMP🌐⁆") &&
            !title.Contains("﴾FROM PopupStackTrace()﴿"))
            title = $"✅❝𝑪𝒉𝒆𝒄𝒌：{title}❞✅";
        if (!title.Contains("⁅markup⁆"))
        {
            title = GeminiSuperTransformer.GeminiSuperSerifBoldItalicTransform(title); /* !! MY NEW SPECIAL WEAPON !!*/
        }
        return title;
    }
    public static void Write(
        string str,
        string? title = null
    )
    {
        title = _DecorateTitle(title);
#if USE_SPECTRE_CONSOLE
        if (title != null) StandardOutput.Render($"{title}: ");
        StandardOutput.Render(str);
#else
        if (title != null) Console.Write($"{title}: ");
        Console.Write(str);
#endif
    }
    public static void WriteLine(
        string str = "",
        string? title = null
    )
    {
        title = _DecorateTitle(title);
#if USE_SPECTRE_CONSOLE
        if (title != null) StandardOutput.Render($"{title}: ");
        StandardOutput.RenderLine(str);
#else
        if (title != null) Console.Write($"{title}: ");
        Console.WriteLine(str);
#endif
    }
    public static void Echo(
        object? x,
        string? title = null,
        bool compact = false,
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null,
        bool removeSurrogatePair = false
    )
    {
        title = _DecorateTitle(title);
        ////_EnsureCursorLeft();
        hideKeys ??= new List<string>();
        if (maxDepth > 0 || maxCount > 0 || hideKeys.Count > 0)
        {
            var eo = FromObject(x);
            x = eo.Clone(
                maxDepth,
                maxCount,
                hideKeys,
                false);
        }
#if USE_SPECTRE_CONSOLE
        if (UseAnsiConsole)
        {
            if (title != null) StandardOutput.Render($"{title}: ");
            if (x != null && x is string str)
                if (StandardOutput.IsMarkupString(str))
                {
                    StandardOutput.RenderLine(str);
                    return;
                }
            var s2 = ToPrintable(x, null, compact, maxDepth,
                removeSurrogatePair);
            StandardOutput.WriteLine(s2);
            return;
        }
#endif
        var s = ToPrintable(x, title, compact, maxDepth,
            removeSurrogatePair);
        Console.WriteLine(s);
        if (EchoRedirector != null) EchoRedirector(s);
    }
    private static StackFrame? _EasyObject_StackFrame_Finder_(StackTrace stackTrace)
    {
        var frames = stackTrace.GetFrames();
        if (frames == null) return null;
        int len = frames.Length;
        for (int i = 1; i < len; i++)
        { /**/ /* !! SKIPs FIRST FRAME !! */
            var frame = frames[i];
            if (frame == null) continue;
            var name = frame.GetFileName();
            if (name == null) continue;
            if (!____InternalDebugOutput____)
            {
                if (name.Contains(@"\nuget.org\EasyObject\EasyObject\"))
                {
                    if (false)
                    {
                        //Log(name, "⭕️System-Internal-File⭕️"); /* DON'T USE Log() HERE; CAUSES STACK OVERFLOW !! */
                        Console.Error.WriteLine($"⭕️System-Internal-File⭕️ {name}");
                    }
                    continue;
                }
            }
            if (false)
            {
                //Log(name, "⭕️User-File located⭕️"); /* DON'T USE Log() HERE; CAUSES STACK OVERFLOW !! */
                Console.Error.WriteLine($"⭕️User--File⭕️ {name}");
            }
            return frame;
        }
        return null;
    }
    public static void Log(
        object? x,
        string? title = null,
        bool compact = false,
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null,
        bool removeSurrogatePair = false,
        bool dontShowLineNumbers = false
    )
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            //var frame = _StackTrace_.GetFrame(1);
            //return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        title = _DecorateTitle(title);
        ////_EnsureCursorLeft();
        hideKeys ??= new List<string>();
        if (maxDepth > 0 || maxCount > 0 || hideKeys.Count > 0)
        {
            var eo = FromObject(x);
            x = eo.Clone(
                maxDepth,
                maxCount,
                hideKeys,
                false);
        }
#if USE_SPECTRE_CONSOLE
        if (UseAnsiConsole)
        {
            StandardError.Render("⁅markup⁆[cyan]⁅🌐LOG🌐⁆[/] ");
            if (title != null) StandardError.Render($"{title}: ");
            if (x != null && x is string str)
                if (StandardError.IsMarkupString(str))
                {
                    StandardError.RenderLine(str);
                    if (ShowLineNumbers && !dontShowLineNumbers)
                        StandardError.RenderLine(
                            $"⁅markup⁆[blue]  ➡️➡️ {MarkupSafeString(CurrentSourceCodeLine())}[/]");
                    return;
                }
            var s2 = ToPrintable(x, null, compact, maxDepth,
                removeSurrogatePair);
            //var s3 = MarkupSafeString(s2);
            StandardError.WriteLine(s2);
            if (ShowLineNumbers && !dontShowLineNumbers)
                StandardError.RenderLine($"⁅markup⁆[blue]  ➡️➡️ {MarkupSafeString(CurrentSourceCodeLine())}[/]");
            return;
        }
#endif
        var s = ToPrintable(x, title, compact, maxDepth,
            removeSurrogatePair);
        Console.Error.WriteLine("⁅🌐LOG🌐⁆ " + s);
        if (ShowLineNumbers && !dontShowLineNumbers) Console.Error.WriteLine($"  ➡️➡️ {CurrentSourceCodeLine()}");
        if (LogRedirector != null)
        {
            LogRedirector("⁅🌐LOG🌐⁆ " + s);
            if (ShowLineNumbers && !dontShowLineNumbers) LogRedirector($"  ➡️➡️ {CurrentSourceCodeLine()}");
        }
    }
    public static void Debug(
        object? x,
        string? title = null,
        bool compact = false,
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null,
        bool removeSurrogatePair = false
    )
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        if (!DebugOutput) return;
        title = _DecorateTitle(title);
        ////_EnsureCursorLeft();
        hideKeys ??= new List<string>();
        if (maxDepth > 0 || maxCount > 0 || hideKeys.Count > 0)
        {
            var eo = FromObject(x);
            x = eo.Clone(
                maxDepth,
                maxCount,
                hideKeys,
                false);
        }
#if USE_SPECTRE_CONSOLE
        if (UseAnsiConsole)
        {
            StandardError.Render("⁅markup⁆[purple]⁅✨DEBUG✨⁆[/] ");
            if (title != null) StandardError.Render($"⁅markup⁆[purple]{MarkupSafeString(title)}:[/] ");
            var s2 = ToPrintable(x, null, compact, maxDepth,
                removeSurrogatePair);
            var s3 = MarkupSafeString(s2);
            StandardError.RenderLine($"⁅markup⁆[purple]{s3}[/]");
            StandardError.RenderLine($"⁅markup⁆  ➡️➡️ [purple]{MarkupSafeString(CurrentSourceCodeLine())}[/]");
            return;
        }
#endif
        var s = ToPrintable(x, title, compact, maxDepth,
            removeSurrogatePair);
        Console.Error.WriteLine("⁅✨DEBUG✨⁆ " + s);
        Console.Error.WriteLine($"  ➡️➡️ {CurrentSourceCodeLine()}");
    }
    public static void Message(
        object? x,
        string? title = null,
        bool compact = false,
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null,
        uint msgBoxFlag = /*MB_ICONINFORMATION*/0x00000040
    )
    {
        title = _DecorateTitle(title);
        if (!HyperOperatingSystem.IsWindowsPlatform())
        {
            Log(x, title, compact, maxDepth, hideKeys: hideKeys);
            return;
        }
        if (title == null) title = "Message";
        hideKeys ??= new List<string>();
        if (maxDepth > 0 || maxCount > 0 || hideKeys.Count > 0)
        {
            var eo = FromObject(x);
            x = eo.Clone(
                maxDepth,
                maxCount,
                hideKeys,
                false);
        }
        var s = ToPrintable(x, null, compact);
        NativeMethods.MessageBoxW(IntPtr.Zero, s, title,
            // https://housoubu.mizusasi.net/data/prog/p003.html
            /*MB_OK*/
            0x00000000 | msgBoxFlag | /*MB_TOPMOST*/0x00040000 | /*MB_SETFOREGROUND*/0x00010000
        );
    }
    public static void Dump(
        EasyObject x,
        string? title = null,
        bool compact = false,
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null,
        bool removeSurrogatePair = false
    )
    {
        if (title != null) title = $"⁅markup⁆[yellow]⁅🌐DUMP🌐⁆{MarkupSafeString(title)}[/]";
        title = _DecorateTitle(title);
        ////_EnsureCursorLeft();
        Echo(
            x,
            title,
            compact,
            maxDepth,
            maxCount,
            hideKeys,
            removeSurrogatePair
        );
    }
    public void Dump(
        string? title = null,
        bool compact = false,
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null,
        bool removeSurrogatePair = false
    )
    {
        //title = _DecorateTitle(title); /* `public static void EasyObject#Dump()` covers this. */
        Dump(this, title, compact, maxDepth, maxCount, hideKeys,
            removeSurrogatePair);
    }
    private EasyObject TryAssoc(string name)
    {
        try
        {
            if (RealList == null) return Null;
            for (var i = 0; i < RealList.Count; i++)
            {
                var pair = RealList[i].AsList!;
                if (pair[0].Cast<string>() == name) return pair[1];
            }
            return Null;
        }
        catch (Exception /*e*/)
        {
            return Null;
        }
    }
    public EasyObject this[string name]
    {
        get
        {
            if (RealList != null) return TryAssoc(name);
            if (RealDictionary == null) return Null;
            EasyObject? eo;
            RealDictionary.TryGetValue(name, out eo);
            if (eo == null) return Null;
            return eo;
        }
        set
        {
            if (RealDictionary == null) RealData = new Dictionary<string, EasyObject>();
            RealDictionary![name] = value;
        }
    }
    public EasyObject this[int pos]
    {
        get
        {
            if (RealList == null) return WrapInternal(null);
            if (RealList.Count < pos + 1) return WrapInternal(null);
            return WrapInternal(RealList[pos]);
        }
        set
        {
            if (pos < 0) throw new ArgumentException("index below 0");
            if (RealList == null) RealData = new List<EasyObject>();
            while (RealList!.Count < pos + 1) RealList.Add(Null);
            RealList[pos] = value;
        }
    }
    public T Cast<T>()
    {
        if (RealData is DateTime dt)
        {
            string? s = null;
            switch (dt.Kind)
            {
                case DateTimeKind.Local:
                    s = dt.ToString("yyyy-MM-ddTHH\\:mm\\:ss.fffffffzzz");
                    break;
                case DateTimeKind.Utc:
                    s = dt.ToString("o");
                    break;
                case DateTimeKind.Unspecified:
                    s = dt.ToString("o").Replace("Z", "");
                    break;
            }
            return (T)Convert.ChangeType(s, typeof(T))!;
        }
        return (T)Convert.ChangeType(RealData, typeof(T))!;
    }
    public List<EasyObject>? AsList => RealList;
    public Dictionary<string, EasyObject>? AsDictionary => RealDictionary;
    public static string FullName(dynamic? x)
    {
        if (x is null) return "null";
        var fullName = ((object)x).GetType().FullName!;
        if (fullName.StartsWith("<>f__AnonymousType")) return "AnonymousType";
        return fullName.Split('`')[0];
    }
    public static implicit operator EasyObject(bool x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(string x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(char x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(short x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(int x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(long x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(ushort x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(uint x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(ulong x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(float x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(double x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(decimal x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(sbyte x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(byte x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(DateTime x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(TimeSpan x)
    {
        return new EasyObject(x);
    }
    public static implicit operator EasyObject(Guid x)
    {
        return new EasyObject(x);
    }
    public void Nullify()
    {
        RealData = null;
    }
    public void Trim(
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null
    )
    {
        EasyObjectEditor.Trim(this, maxDepth, maxCount, hideKeys);
    }
    public EasyObject Clone(
        uint maxDepth = 0,
        uint maxCount = 0,
        List<string>? hideKeys = null,
        bool always = true
    )
    {
        return EasyObjectEditor.Clone(this, maxDepth, maxCount, hideKeys, always);
    }
    public EasyObject? Shift()
    {
        if (RealList == null) return null;
        if (RealList.Count == 0) return null;
        var result = RealList[0];
        RealList.RemoveAt(0);
        return result;
    }
    public EasyObject Shuffle()
    {
        if (RealList != null)
        {
            var list2 = RealList!.Select(i => i).OrderBy(_ => Guid.NewGuid()).ToList();
            return FromObject(list2);
        }
        if (RealDictionary != null)
        {
            var keys = RealDictionary.Keys.Select(i => i).OrderBy(_ => Guid.NewGuid()).ToList();
            var result = NewObject();
            foreach (var key in keys) result[key] = RealDictionary[key];
            return result;
        }
        return Clone();
    }
    private static readonly Random Rnd = new();
    public static int PickRandomItem<T>(List<T> list)
    {
        if (list.Count == 0) return -1;
        var index = Rnd.Next(list.Count);
        return index;
    }
    public EasyObject Pick(int n)
    {
        var result = NewArray();
        if (RealList != null)
        {
            var cloneList =
                AsList!.Select(i => i)
                    .ToList(); // !! SHALLOW COPY...IN ORDER TO RETURN ORIGINAL ELEMTNS AS PICKS !!
            if (n > RealList.Count) n = RealList.Count;
            for (var i = 0; i < n; i++)
            {
                var pick = PickRandomItem(cloneList);
                result.Add(cloneList[pick]);
                cloneList.RemoveAt(pick);
            }
        }
        if (RealDictionary != null)
        {
            var keys = Keys;
            if (n > keys.Count) n = keys.Count;
            for (var i = 0; i < n; i++)
            {
                var pick = PickRandomItem(keys);
                result.Add(keys[pick]);
                keys.RemoveAt(pick);
            }
        }
        return FromObject(result);
    }
    public EasyObject Reverse()
    {
        if (RealList != null)
        {
            var list2 = RealList!.AsEnumerable().Reverse().Take(5).ToList();
            return FromObject(list2);
        }
        if (RealDictionary != null)
        {
            var keys = RealDictionary.Keys.AsEnumerable().Reverse().Take(5).ToList();
            var result = NewObject();
            foreach (var key in keys) result[key] = RealDictionary[key];
            return result;
        }
        return Clone();
    }
    public EasyObject Skip(int n)
    {
        if (RealList != null)
        {
            var list2 = RealList!.Select(i => i).Skip(n).ToList();
            return FromObject(list2);
        }
        if (RealDictionary != null)
        {
            var keys = RealDictionary.Keys.Select(i => i).Skip(n).ToList();
            var result = NewObject();
            foreach (var key in keys) result[key] = RealDictionary[key];
            return result;
        }
        return Clone();
    }
    public EasyObject Take(int n, bool deep = false)
    {
#if false
        if (RealList != null) {
            var list2 = RealList!.Select(i => i).Take(n).ToList();
            return FromObject(list2);
        }
        if (RealDictionary != null) {
            var keys = RealDictionary.Keys.Select(i => i).Take(n).ToList();
            var result = NewObject();
            foreach (var key in keys) result[key] = RealDictionary[key];
            return result;
        }
        return Clone();
#else
        if (deep)
        {
            return EasyObjectEditor.DeepTake(this, n);
        }
        else
        {
            return EasyObjectEditor.ShallowTake(this, n);
        }
#endif
    }
    public string[] AsStringArray
    {
        get
        {
            if (RealList != null)
                return
                    RealList!
                        .Select(i =>
                            i.IsString ? i.Cast<string>() : i.ToJson(keyAsSymbol: true, indent: false))
                        .ToArray();
            if (RealDictionary != null) return RealDictionary.Keys.Select(i => i).ToArray();
            return [];
        }
    }
    public List<string> AsStringList => AsStringArray.ToList();
    public void ImportFromPlainObject(object? x)
    {
        var eo = FromObject(x);
        RealData = eo.RealData;
    }
    public void ImportFromCommonJson(string x)
    {
        var eo = FromJson(x);
        RealData = eo.RealData;
    }
    public string ExportToCommonJson()
    {
        return ToJson(
            true
        );
    }
    public object? ExportToPlainObject()
    {
        return new PlainObjectConverter(null, ForceAscii).Parse(RealData);
    }
    public dynamic? ExportToDynamicObject()
    {
        return EasyObjectEditor.ExportToExpandoObject(this);
    }
    public static string ObjectToJson(object? x, bool indent = false)
    {
        return FromObject(x).ToJson(indent);
    }
    public static object? ObjectToObject(object? x, bool asDynamicObject = false)
    {
        return FromObject(x).ToObject(asDynamicObject);
    }
    public static string ToClickableUri(string pathOrUrl)
    {
        if (pathOrUrl.StartsWith("http:") || pathOrUrl.StartsWith("https:") || pathOrUrl.StartsWith("file:"))
            return pathOrUrl;
        var filePath = pathOrUrl;
        filePath = Path.GetFullPath(filePath);
        return new Uri(filePath).AbsoluteUri;
    }
    public static void LogWebLink(string title, string url)
    {
        url = ToClickableUri(url);
#if USE_SPECTRE_CONSOLE
        if (UseAnsiConsole)
            Log(
                $"⁅markup⁆[green][link={url}]{MarkupSafeString(title)}[/][/] => [blue]{MarkupSafeString(url)}[/]");
        else
            Log($"{MarkupSafeString(title)} => {MarkupSafeString(url)}");
#else
        Log($"{title} => {url}");
#endif
    }
    public static void EchoWebLink(string title, string url)
    {
        url = ToClickableUri(url);
#if USE_SPECTRE_CONSOLE
        if (UseAnsiConsole)
            Echo(
                $"⁅markup⁆[green][link={url}]{MarkupSafeString(title)}[/][/] => [blue]{MarkupSafeString(url)}[/]");
        else
            Echo($"{MarkupSafeString(title)} => {MarkupSafeString(url)}");
#else
        Echo($"{title} => {url}");
#endif
    }
    private static List<string> TextToLines(string text)
    {
        List<string> lines = [];
        using (var sr = new StringReader(text))
        {
            string? line;
            while ((line = sr.ReadLine()) != null) lines.Add(line);
        }
        return lines;
    }
    public static string ReplacePathsWithUrls(string stackTrace)
    {
#if true
        //return stackTrace;
#endif
        // https://shorturl.ly/FToES C# search through string like stack trace for source code path and replace all of them to a "file:" urls - Google
        stackTrace = stackTrace.Replace("場所 ", "in ");
        stackTrace = stackTrace.Replace(":行 ", ":line ");
        // This regex looks for common file path patterns, especially those with drive letters (C:\)
        // or starting with a slash (/) often followed by common extensions like .cs, .vb, etc., within the context of a stack trace line.
        // The pattern aims to capture the full file path including extension and line number info if present.
        // Group 1 captures the path part for replacement.
        var filePathRegex =
            new Regex(@"(?:in\s+)(?<path>[a-zA-Z]:\\(?:[^<>:""/\\|?*]+\\)*[^<>:""/\\|?*]+):line\s+(?<line_num>\d+)$",
                RegexOptions.Multiline | RegexOptions.IgnoreCase);
        // Use a MatchEvaluator delegate for the replacement to apply the Uri conversion logic to each match.
        var result = filePathRegex.Replace(stackTrace, match =>
        {
            var filePath = match.Groups["path"].Value;
            //Console.WriteLine($"filePath={filePath}");
            var line_num = match.Groups["line_num"].Value;
            //Console.WriteLine($"line_num(1)={line_num}");
            line_num = line_num.Replace(":line ", "");
            //Console.WriteLine($"line_num(2)={line_num}");
            try
            {
                // The System.Uri constructor handles the specific formatting requirements for file URIs,
                // including correct handling of slashes and special characters like spaces.
                var fileUri = new Uri(filePath);
                // We use AbsoluteUri which correctly formats the scheme (file://) and path for a URL.
                //Console.WriteLine($"line_num(3)={line_num}");
                var result = $"in {fileUri.AbsoluteUri} : line {line_num}";
                //Console.WriteLine($"result={result}");
                return result;
            }
            catch (UriFormatException)
            {
                // Fallback for paths that the Uri class might not handle correctly (e.g., highly unusual formats)
                return match.Value;
            }
        });
        result = result.Replace("   in ", "   at ");
        return result;
    }
    public static void Abort(object? message = null, int exitCode = 1)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        ShowDetail = false;
        ShowLineNumbers = false;
        UseAnsiConsole = true;
        Log("⁅markup⁆[red][[!! ABORTING PROGRAM !!]][/]");
        //UseAnsiConsole = false;
        if (message != null && !(message is Exception)) Log(message, "MESSAGE (FOR ABORTING PROGRAM)");
        if (message is Exception e)
        {
            var exTrace = e.ToString();
            try
            {
                exTrace = ReplacePathsWithUrls(exTrace);
                Console.Error.WriteLine(
                    exTrace
                );
                _ViewInFavoriteEditor(CuurentStackFrame());
                Message(exTrace, "EXCEPTION (FOR ABORTING PROGRAM)", msgBoxFlag: /*MB_ICONERROR*/ 0x00000010);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                _ViewInFavoriteEditor(CuurentStackFrame());
                Message(ex.ToString(), "EXCEPTION (FOR ABORTING PROGRAM)",
                    msgBoxFlag: /*MB_ICONERROR*/ 0x00000010);
            }
            //UseAnsiConsole = true;
            Log($"⁅markup⁆[red][[!! ABORTING...WITH EXIT CODE {exitCode} !!]][/]");
            _ViewInFavoriteEditor(CuurentStackFrame());
            Message(new { message, exitCode }, $"!! ABORTING...WITH EXIT CODE {exitCode} !!",
                msgBoxFlag: /*MB_ICONERROR*/ 0x00000010);
            Environment.Exit(exitCode);
        }
        var st = new StackTrace(true);
        var trace = st.ToString();
        ////var trace = Environment.StackTrace;
        var lines = TextToLines(trace);
        lines = lines.Skip(2).ToList();
        trace = "\n" + string.Join("\n", lines);
        trace = ReplacePathsWithUrls(trace);
        Log(trace, "STACK TRACE");
        //UseAnsiConsole = true;
        Log($"⁅markup⁆[red][[!! ABORTING...WITH EXIT CODE {exitCode} !!]][/]");
        _ViewInFavoriteEditor(CuurentStackFrame());
        Message(message, "||◣ABORT(UNTITLED)◥||", msgBoxFlag: /*MB_ICONERROR*/ 0x00000010);
        Environment.Exit(exitCode);
    }
    public static void PopupStackTrace(object? message = null)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        // Serif Bold Italic: ⁅𝑶𝑹𝑰𝑮𝑰𝑵𝑨𝑳 𝑨𝑺𝑪𝑰𝑰 𝑪𝑶𝑫𝑬⁆ 𝑨 𝑩 𝑪 𝑫 𝑬 𝑭 𝑮 𝑯 𝑰 𝑱 𝑲 𝑳 𝑴 𝑵 𝑶 𝑷 𝑸 𝑹 𝑺 𝑻 𝑼 𝑽 𝑾 𝑿 𝒀 𝒁 𝒂𝒃𝒄𝒅𝒆𝒇𝒈𝒉𝒊𝒋𝒌𝒍𝒎𝒏𝒐𝒑𝒒𝒓𝒔𝒕𝒖𝒗𝒘𝒙𝒚𝒛 0123456789
        if (message != null)
        {
            Log(message, title: "✅MESSAGE ﴾FROM PopupStackTrace()﴿✅");
            Message(message, title: "✅MESSAGE ﴾FROM PopupStackTrace()﴿✅");
        }
        var st = new StackTrace(true);
        var trace = _StackTrace_.ToString();
        Log(trace, "✅STACK TRACE ﴾FROM PopupStackTrace()﴿✅");
        Message(trace, "✅STACK TRACE ﴾FROM PopupStackTrace()﴿✅");
    }
    public static void Break(object? x = null, string? title = null)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        if (title == null) title = "||◣BREAK(UNTITLED)◥||";
        var currLine = CurrentSourceCodeLine( /*true*/);
        var message = currLine.Trim();
        if (x != null) message += "\n" + ToPrintable(x);
        _ViewInFavoriteEditor(CuurentStackFrame());
        Message(message, title);
    }
    private static void _ViewInFavoriteEditor( /*string currLine, */
        StackFrame? currFrame,
        bool wait = false
    )
    {
        EasyObjectDetails._ViewInFavoriteEditor(currFrame, wait);
    }
    public static void TerminateOnFailure(Exception ex, object? hint, int exitCode = 1,
        StackFrame? currentStackFrame = null)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        ShowDetail = false;
        ShowLineNumbers = false;
        UseAnsiConsole = true;
        Log("⁅markup⁆[red][[!! TERMINATING PROGRAM ON FAILURE !!]][/]");
        Log($"⁅markup⁆[red]{MarkupSafeString(CurrentSourceCodeLine())}[/]");
        if (hint != null)
        {
            Log(hint, "HINT MESSAGE (REGARDING THIS FAILURE)");
            _ViewInFavoriteEditor(currFrame: (currentStackFrame != null ? currentStackFrame : CuurentStackFrame()));
            Message(hint, "HINT MESSAGE (REGARDING THIS FAILURE)",
                msgBoxFlag: /*MB_ICONERROR*/ 0x00000010);
        }
        WriteLine(
            $"⁅markup⁆[blue]{MarkupSafeString(ReplacePathsWithUrls(ex.ToString()))}[/]",
            "⁅markup⁆[blue]EXCEPTION[/]");
        Log($"⁅markup⁆[red][[!! TERMINATING PROGRAM ON FAILURE...WITH EXIT CODE {exitCode} !!]][/]");
        _ViewInFavoriteEditor(currFrame: (currentStackFrame != null ? currentStackFrame : CuurentStackFrame()));
        Message($"!! TERMINATING PROGRAM ON FAILURE...WITH EXIT CODE {exitCode} !!",
            msgBoxFlag: /*MB_ICONERROR*/ 0x00000010);
        Environment.Exit(exitCode);
    }
    public static void AssertTrue(bool condition, object? hint = null)
    {
        if (!condition)
        {
            hint ??= "Assertion failed: condition is false.";
            throw new Exception(ToPrintable(hint));
        }
    }
    public static void ExpectTrue(bool condition, object? hint = null, int exitCode = 1)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        try
        {
            AssertTrue(condition, hint);
        }
        catch (Exception ex)
        {
            TerminateOnFailure(ex, hint, exitCode);
        }
    }
    public static void AssertFalse(bool condition, object? hint = null)
    {
        if (!condition)
        {
            hint ??= "Assertion failed: condition is true.";
            throw new Exception(ToPrintable(hint));
        }
    }
    public static void ExpectFalse(bool condition, object? hint = null, int exitCode = 1)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        try
        {
            AssertFalse(condition, hint);
        }
        catch (Exception ex)
        {
            TerminateOnFailure(ex, hint, exitCode);
        }
    }
    public static void AssertIdentical(object? expected, object? actual, object? hint = null)
    {
        //bool condition = expected.DeeplyEquals(actual);
        bool condition = FromObject(expected).ToJson() == FromObject(actual).ToJson();
        if (!condition)
        {
            hint ??= "Assertion failed: not identical.";
            throw new Exception(ToPrintable(hint));
        }
    }
    public static void ExpectIdentical(object? expected, object? actual, object? hint = null, int exitCode = 1)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        try
        {
            AssertIdentical(expected, actual, hint);
        }
        catch (Exception ex)
        {
            TerminateOnFailure(ex, hint, exitCode);
        }
    }
    public static void AssertNotIdentical(object? expected, object? actual, object? hint = null)
    {
        bool condition = FromObject(expected).ToJson() == FromObject(actual).ToJson();
        if (condition)
        {
            hint ??= "Assertion failed: identical.";
            throw new Exception(ToPrintable(hint));
        }
    }
    public static void ExpectNotIdentical(object? expected, object? actual, object? hint = null, int exitCode = 1)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        try
        {
            AssertNotIdentical(expected, actual, hint);
        }
        catch (Exception ex)
        {
            TerminateOnFailure(ex, hint, exitCode);
        }
    }
    public static void AssertBound(object? x, object? hint = null)
    {
        //Assert.IsNotNull(x, ToPrintable(hint));
        bool condition = x != null;
        if (!condition)
        {
            hint ??= "Assertion failed: value is null.";
            throw new Exception(ToPrintable(hint));
        }
    }
    public static void ExpectBound(object? x, object? hint = null, int exitCode = 1)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        try
        {
            AssertBound(x);
        }
        catch (Exception ex)
        {
            TerminateOnFailure(ex, hint, exitCode);
        }
    }
    public static void AssertNotBound(object? x, object? hint = null)
    {
        bool condition = x == null;
        if (!condition)
        {
            hint ??= "Assertion failed: value is not null.";
            throw new Exception(ToPrintable(hint));
        }
    }
    public static void ExpectNotBound(object? x, object? hint = null, int exitCode = 1)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        try
        {
            AssertNotBound(x);
        }
        catch (Exception ex)
        {
            TerminateOnFailure(ex, hint, exitCode);
        }
    }
    public static void Pass(string? testName = null)
    {
        var _StackTrace_ = new System.Diagnostics.StackTrace(true);
        StackFrame? CuurentStackFrame()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            // var frame = _StackTrace_.GetFrame(1);
            // return frame;
            return _EasyObject_StackFrame_Finder_(_StackTrace_);
        }
        string CurrentSourceCodeLine()
        {
            // Author: ❝Gemini (Google Large Language Model)❞さん
            // See: https://gemini.google.com/share/9377a3e5f18f
            var frame = CuurentStackFrame();
            var file = frame?.GetFileName();
            var line = frame?.GetFileLineNumber();
            // PDB があれば、ファイル名と行番号がメッセージに乗る
            string location = (file != null) ? $"at {ToClickableUri(file)} : {line}" : "";
            return $"{location}";
        }
        // Serif Bold Italic: ⁅𝑶𝑹𝑰𝑮𝑰𝑵𝑨𝑳 𝑨𝑺𝑪𝑰𝑰 𝑪𝑶𝑫𝑬⁆ 𝑨𝑩𝑪𝑫𝑬𝑭𝑮𝑯𝑰𝑱𝑲𝑳𝑴𝑵𝑶𝑷𝑸𝑹𝑺𝑻𝑼𝑽𝑾𝑿𝒀𝒁 𝒂𝒃𝒄𝒅𝒆𝒇𝒈𝒉𝒊𝒋𝒌𝒍𝒎𝒏𝒐𝒑𝒒𝒓𝒔𝒕𝒖𝒗𝒘𝒙𝒚𝒛 0123456789
        var filePath = CuurentStackFrame()?.GetFileName();
        if (filePath == null) filePath = "UNKNOWN FILE"; else filePath = HyperOperatingSystem.GetBaseName(filePath, strongAlgorithm: true);
        var lineNum = CuurentStackFrame()?.GetFileLineNumber();
        if (lineNum == null) lineNum = 0;
        if (testName == null)
        {
            Echo(CurrentSourceCodeLine(), title: $"✅❝▶▶▶ REACHED ﴾{filePath}:{lineNum}﴿ ▶▶▶❞✅");
        }
        else
        {
            Echo(CurrentSourceCodeLine(), title: $"✅❝▶▶▶ REACHED {testName}﴾{filePath}:{lineNum}﴿ ▶▶▶❞✅");
        }
    }
    private static class NativeMethods
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int MessageBoxW(
            IntPtr hWnd, string lpText, string lpCaption, uint uType);
    }
}
