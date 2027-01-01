using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

class Judge : Form {
    public const string Home = @"D:\Program Files (x86)\Dev-Cpp";
    static readonly string Bin = Home + @"\MinGW64\bin";
    static string PaperFolder(int n){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,n==0?"ExamA":"ExamB");}
    string Folder {get{return PaperFolder(paper);}}
    const string Template = "#include <stdio.h>\n#include <string.h>\n\nint main(void) {\n    // TODO\n    return 0;\n}";
    public class Problem {
        public string Id,Name,Description,Code;
        public int Points;
        public string[] Cases;
        public bool Reading {get{return Id.StartsWith("READ") || Id.StartsWith("B_READ");}}
        public bool Fill {get{return Id.StartsWith("FILL") || Id.StartsWith("B_FILL");}}
        public bool Inline {get{return Reading||Fill;}}
        public Problem(string id,string name,int points,string desc,string code,params string[] cases) {
            Id=id; Name=name; Points=points; Description=desc; Code=code==""?Template:code; Cases=cases;
        }
    }
    public static readonly Problem[] PaperA = {
        new Problem("READ1","局部与静态变量",10,"写出程序的两行输出，保留逗号。","#include <stdio.h>\nvoid show(int n) {\n    static int s = 1;\n    int t = 1;\n    s += n;\n    t += n;\n    printf(\"%d,%d\\n\", s, t);\n}\nint main(void) {\n    show(3);\n    show(2);\n    return 0;\n}","4,4\n6,3","s 只初始化一次，第二次调用从 4 开始累加。t 每次都从 1 开始。"),
        new Problem("READ2","指针与传值",10,"写出函数内部和 main 中的两行输出，保留逗号。","#include <stdio.h>\nvoid adjust(int x, int *p) {\n    x += 2;\n    *p -= x;\n    printf(\"%d,%d\\n\", x, *p);\n}\nint main(void) {\n    int a = 3, b = 12;\n    adjust(a, &b);\n    printf(\"%d,%d\\n\", a, b);\n    return 0;\n}","5,7\n3,7","x 是 a 的副本，修改 x 不影响 a。指针 p 指向 b，因此 b 变为 12 − 5。"),
        new Problem("FILL1","倒数求和",10,"输入整数 n（1～1000），求 1 + 1/2 + … + 1/n，保留 4 位小数。补全循环条件和累加项。","#include <stdio.h>\nint main(void) {\n    int n, i = 1;\n    double sum = 0;\n    scanf(\"%d\", &n);\n    while (__1__) {\n        sum += __2__;\n        i++;\n    }\n    printf(\"%.4f\\n\", sum);\n    return 0;\n}","4","2.0833","1","1.0000","2","1.5000","3","1.8333","10","2.9290","1000","7.4855"),
        new Problem("FILL2","寻找最大值",10,"先输入 n（1～100），再输入 n 个整数，均在 −10000～10000 之间。补全初值和判断条件，输出最大值。","#include <stdio.h>\nint main(void) {\n    int n, a[100], i, best;\n    scanf(\"%d\", &n);\n    for (i = 0; i < n; i++)\n        scanf(\"%d\", &a[i]);\n    best = __1__;\n    for (i = 1; i < n; i++)\n        if (__2__) best = a[i];\n    printf(\"%d\\n\", best);\n    return 0;\n}","4 3 8 1 6","8","1 -9","-9","3 -2 -6 -8","-2","4 -7 -3 -3 -9","-3","2 -10000 10000","10000","100 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 -9 0","0"),
        new Problem("PROG1","倒序字母",15,"输入整数 n（1～26），从 Z 向前输出 n 个大写英文字母，相邻字母之间用空格分隔。","","4","Z Y X W","1","Z","2","Z Y","13","Z Y X W V U T S R Q P O N","26","Z Y X W V U T S R Q P O N M L K J I H G F E D C B A"),
        new Problem("PROG2","递推数列",15,"输入 n（1～30）。给定 a[1] = 2，a[2] = 3，之后 a[i] = a[i-1] + 2 × a[i-2]。用数组保存并按顺序输出前 n 项，空格分隔。","","6","2 3 7 13 27 53","1","2","2","2 3","3","2 3 7","12","2 3 7 13 27 53 107 213 427 853 1707 3413","30","2 3 7 13 27 53 107 213 427 853 1707 3413 6827 13653 27307 54613 109227 218453 436907 873813 1747627 3495253 6990507 13981013 27962027 55924053 111848107 223696213 447392427 894784853"),
        new Problem("PROG3","提取奇数字符",15,"第一行是整数 n（1～20），接下来每行有一个长度不超过 80 的无空格字符串。编写函数，按原顺序将其中的奇数数字拼成整数。每行输出一个结果，没有奇数数字时输出 0。每串至多含 9 个奇数数字。","","3\na3b25\nX004\n1t9","35\n0\n19","1\nabc","0","2\n97531\n2223","97531\n3","1\n999999999","999999999","3\n0\n1\nA1a1","0\n1\n11"),
        new Problem("PROG4","课程最高分",15,"第一行输入学生人数 n（1～100）。随后 n 行各有课程号（1～4）和成绩（0～100），均为整数。按课程号从小到大输出 4 行，每行依次为课程号、选课人数、最高分。无人选课时最高分记为 -1。","","4\n2 80\n1 90\n2 95\n4 0","1 1 90\n2 2 95\n3 0 -1\n4 1 0","1\n3 0","1 0 -1\n2 0 -1\n3 1 0\n4 0 -1","3\n1 100\n1 100\n1 20","1 3 100\n2 0 -1\n3 0 -1\n4 0 -1","4\n4 1\n3 2\n2 3\n1 4","1 1 4\n2 1 3\n3 1 2\n4 1 1","100\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55\n4 55","1 0 -1\n2 0 -1\n3 0 -1\n4 100 55"),
    };
    public static readonly Problem[] PaperB = {
        new Problem("B_READ1","作用域与累加",10,"写出程序的两行输出，保留逗号。注意同名变量的作用域。","#include <stdio.h>\nint x = 2;\nint f(int n) {\n    static int s = 1;\n    s += n;\n    x += 2;\n    return s + x;\n}\nint main(void) {\n    int x = 3, a = f(x);\n    printf(\"%d,%d\\n\", a, x);\n    printf(\"%d,%d\\n\", f(a), x);\n    return 0;\n}","8,3\n18,3","两次调用后 s 分别为 4、12，全局 x 分别为 4、6。main 中的局部 x 一直为 3。"),
        new Problem("B_READ2","指针与数组",10,"写出两行输出，保留逗号。注意两次调用传入的起始地址不同。","#include <stdio.h>\nvoid shift(int *p) {\n    int t = p[0];\n    p[0] += p[1];\n    p[1] = t - p[1];\n}\nint main(void) {\n    int a[] = {4, 1, 2};\n    shift(a + 1);\n    printf(\"%d,%d\\n\", a[1], a[2]);\n    shift(a);\n    printf(\"%d,%d\\n\", a[0], a[1]);\n    return 0;\n}","3,-1\n7,1","第一次修改 a[1] 和 a[2]，数组变为 {4, 3, -1}。第二次修改前两项，数组变为 {7, 1, -1}。"),
        new Problem("B_FILL1","交错级数",10,"输入整数 n（1～1000）。计算 1 − 1/3 + 1/5 − 1/7 + … 的前 n 项和，保留 4 位小数。补全每项的表达式和符号更新式。","#include <stdio.h>\nint main(void) {\n    int n, sign = 1;\n    double sum = 0;\n    scanf(\"%d\", &n);\n    for (int i = 1; i <= n; i++) {\n        sum += __1__;\n        sign = __2__;\n    }\n    printf(\"%.4f\\n\", sum);\n    return 0;\n}","4","0.7238","1","1.0000","2","0.6667","5","0.8349","99","0.7879","1000","0.7851"),
        new Problem("B_FILL2","有序去重",10,"先输入 n（1～100），再输入 n 个非递减整数，绝对值不超过 1000。补全判断条件和写入下标，原地去重后按原顺序输出。","#include <stdio.h>\nint main(void) {\n    int a[100], n, k = 1;\n    scanf(\"%d\", &n);\n    for (int i = 0; i < n; i++)\n        scanf(\"%d\", &a[i]);\n    for (int i = 1; i < n; i++)\n        if (__1__) {\n            a[__2__] = a[i];\n            k++;\n        }\n    for (int i = 0; i < k; i++)\n        printf(\"%d \", a[i]);\n    return 0;\n}","5 1 1 2 2 4","1 2 4","1 -7","-7","4 0 0 0 0","0","6 -3 -3 -1 0 0 2","-3 -1 0 2","5 -4 -2 0 2 4","-4 -2 0 2 4","100 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 2 3","1 2 3"),
        new Problem("B_PROG1","数字旋转",15,"输入正整数 n（1～10⁹）和整数 k（0～100）。将 n 的十进制数字循环右移 k 位，最右一位移到最左。输出时保留原位数，包括移到开头的 0。","","12340 2","40123","7 99","7","1200 1","0120","12345 0","12345","1000000000 9","0000000001","9876 100","9876","147 8","471"),
        new Problem("B_PROG2","最长递增段",15,"第一行输入 n（1～100），第二行输入 n 个整数，绝对值不超过 10⁴。找出最长的连续严格递增段，输出起始位置和长度。位置从 1 开始，并列时选最早的一段。","","8\n2 3 1 4 6 0 1 2","3 3","1\n-5","1 1","5\n9 8 7 6 5","1 1","6\n1 1 2 3 3 4","2 3","6\n1 0 -3 -2 0 4","3 4","100\n-50 -49 -48 -47 -46 -45 -44 -43 -42 -41 -40 -39 -38 -37 -36 -35 -34 -33 -32 -31 -30 -29 -28 -27 -26 -25 -24 -23 -22 -21 -20 -19 -18 -17 -16 -15 -14 -13 -12 -11 -10 -9 -8 -7 -6 -5 -4 -3 -2 -1 0 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29 30 31 32 33 34 35 36 37 38 39 40 41 42 43 44 45 46 47 48 49","1 100","5\n3 3 3 3 3","1 1"),
        new Problem("B_PROG3","数字串求和",15,"第一行输入 n（1～20），随后每行一个长度不超过 80 的无空格字符串。连续数字组成一个非负整数，其他字符均为分隔符。每行输出这些整数之和，无数字输出 0。每段数字最多 6 位。","","3\nA12b003c5\nabc\n8-10","20\n0\n18","1\n123456","123456","2\n0A01B2\n00x007","3\n7","1\nab1-99__3a","103","1\n999999x999999x999999x999999x999999x999999x999999x999999x999999x999999x999999x123","11000112","2\n1x2x3\nabc90","6\n90"),
        new Problem("B_PROG4","成绩排名",15,"第一行输入人数 n（1～100），随后每行输入唯一学号（1～9999）和两门整数成绩（各 0～100）。按总分降序排列，同分按学号升序。同分同名次，名次等于总分更高的人数加 1。每行输出名次、学号、总分。","","4\n12 80 90\n3 90 80\n8 99 99\n5 60 70","1 8 198\n2 3 170\n2 12 170\n4 5 130","1\n99 0 0","1 99 0","3\n9 0 0\n1 0 0\n3 0 0","1 1 0\n1 3 0\n1 9 0","5\n8 100 100\n4 99 100\n1 100 100\n3 0 0\n5 100 99","1 1 200\n1 8 200\n3 4 199\n3 5 199\n5 3 0","3\n11 8 8\n2 3 4\n1 90 0","1 1 90\n2 11 16\n3 2 7","100\n100 0 0\n99 1 0\n98 2 0\n97 3 0\n96 4 0\n95 5 0\n94 6 0\n93 7 0\n92 8 0\n91 9 0\n90 0 0\n89 1 0\n88 2 0\n87 3 0\n86 4 0\n85 5 0\n84 6 0\n83 7 0\n82 8 0\n81 9 0\n80 0 0\n79 1 0\n78 2 0\n77 3 0\n76 4 0\n75 5 0\n74 6 0\n73 7 0\n72 8 0\n71 9 0\n70 0 0\n69 1 0\n68 2 0\n67 3 0\n66 4 0\n65 5 0\n64 6 0\n63 7 0\n62 8 0\n61 9 0\n60 0 0\n59 1 0\n58 2 0\n57 3 0\n56 4 0\n55 5 0\n54 6 0\n53 7 0\n52 8 0\n51 9 0\n50 0 0\n49 1 0\n48 2 0\n47 3 0\n46 4 0\n45 5 0\n44 6 0\n43 7 0\n42 8 0\n41 9 0\n40 0 0\n39 1 0\n38 2 0\n37 3 0\n36 4 0\n35 5 0\n34 6 0\n33 7 0\n32 8 0\n31 9 0\n30 0 0\n29 1 0\n28 2 0\n27 3 0\n26 4 0\n25 5 0\n24 6 0\n23 7 0\n22 8 0\n21 9 0\n20 0 0\n19 1 0\n18 2 0\n17 3 0\n16 4 0\n15 5 0\n14 6 0\n13 7 0\n12 8 0\n11 9 0\n10 0 0\n9 1 0\n8 2 0\n7 3 0\n6 4 0\n5 5 0\n4 6 0\n3 7 0\n2 8 0\n1 9 0","1 1 9\n1 11 9\n1 21 9\n1 31 9\n1 41 9\n1 51 9\n1 61 9\n1 71 9\n1 81 9\n1 91 9\n11 2 8\n11 12 8\n11 22 8\n11 32 8\n11 42 8\n11 52 8\n11 62 8\n11 72 8\n11 82 8\n11 92 8\n21 3 7\n21 13 7\n21 23 7\n21 33 7\n21 43 7\n21 53 7\n21 63 7\n21 73 7\n21 83 7\n21 93 7\n31 4 6\n31 14 6\n31 24 6\n31 34 6\n31 44 6\n31 54 6\n31 64 6\n31 74 6\n31 84 6\n31 94 6\n41 5 5\n41 15 5\n41 25 5\n41 35 5\n41 45 5\n41 55 5\n41 65 5\n41 75 5\n41 85 5\n41 95 5\n51 6 4\n51 16 4\n51 26 4\n51 36 4\n51 46 4\n51 56 4\n51 66 4\n51 76 4\n51 86 4\n51 96 4\n61 7 3\n61 17 3\n61 27 3\n61 37 3\n61 47 3\n61 57 3\n61 67 3\n61 77 3\n61 87 3\n61 97 3\n71 8 2\n71 18 2\n71 28 2\n71 38 2\n71 48 2\n71 58 2\n71 68 2\n71 78 2\n71 88 2\n71 98 2\n81 9 1\n81 19 1\n81 29 1\n81 39 1\n81 49 1\n81 59 1\n81 69 1\n81 79 1\n81 89 1\n81 99 1\n91 10 0\n91 20 0\n91 30 0\n91 40 0\n91 50 0\n91 60 0\n91 70 0\n91 80 0\n91 90 0\n91 100 0"),
    };
    Problem[] Problems {get{return paper==0?PaperA:PaperB;}}
    int paper;
    readonly int[] resume=new int[2];
    Key[] paperKeys=new Key[2];
    void SwitchPaper(int index){
        if(index==paper||busy)return;
        try{Directory.CreateDirectory(PaperFolder(index));}
        catch(Exception ex){Display(ex.Message);return;}
        resume[paper]=current;
        paper=index;
        Text="C语言本地评测系统   ·   期末模拟卷 "+(paper==0?"A":"B");
        for(int i=0;i<tabs.Length;i++)tabs[i].AccessibleName=Problems[i].Name;
        ShowQuestion(resume[paper]);
    }
    Key PaperButton(int index){
        string label=index==0?"A 卷":"B 卷";
        var key=AddKey(label,Paper,delegate{SwitchPaper(index);},delegate(Graphics g,bool hover){
            bool selected=index==paper;
            Box(g,selected?Brand:hover?Tint:Bg,0,0,78,36,9);
            Txt(g,label,0,0,78,36,15,selected?Paper:Ink,true,1);
        });
        key.SetBounds(271+index*84,19,78,36);
        return key;
    }
    public static string Grade(Problem q,string answer) {
        if(q.Reading) {
            if(answer.Trim()=="") return "请先填写程序输出。";
            if(System.Text.RegularExpressions.Regex.Replace(answer.Trim().Replace("\r","").Replace('，',','),@"[ \t]+","")==q.Cases[0])
                return "AC  回答正确\r\n"+q.Cases[1];
            return "WA  输出不符，请检查每次调用的结果。";
        }
        if(q.Fill){
            var parts=Parts(answer);
            for(int i=0;i<2;i++){
                if(string.IsNullOrWhiteSpace(parts[i]))return "请填写第 "+(i+1)+" 空";
                if(parts[i].IndexOfAny(new[]{';','{','}','#'})>=0)return "第 "+(i+1)+" 空只填表达式";
            }
            answer=System.Text.RegularExpressions.Regex.Replace(q.Code,@"__([12])__",m=>parts[int.Parse(m.Groups[1].Value)-1].Trim());
        }
        return Check(q,answer);
    }
    static string[] Parts(string s){return (s.Replace("\r","")+"\n").Split('\n');}
    static string Read(StreamReader reader,Process process) {
        char[] buf=new char[32769];
        int n=reader.ReadBlock(buf,0,buf.Length);
        if(n==buf.Length) Stop(process);
        return new string(buf,0,n);
    }
    static void Stop(Process p) {
        try { if(!p.HasExited) p.Kill(); } catch(InvalidOperationException) {}
    }
    static string Run(string dir,string exe,string args,string input,int limit,out string output) {
        var info=new ProcessStartInfo(exe,args) {
            WorkingDirectory=dir, UseShellExecute=false, CreateNoWindow=true,
            RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true
        };
        info.EnvironmentVariables["PATH"]=Bin+";"+Environment.GetEnvironmentVariable("PATH");
        info.EnvironmentVariables["LANG"]="C";
        using(var p=Process.Start(info)) {
            var stdout=Task.Run(()=>Read(p.StandardOutput,p));
            var stderr=Task.Run(()=>Read(p.StandardError,p));
            try { p.StandardInput.WriteLine(input); p.StandardInput.Close(); } catch(IOException) {}
            bool timeout=!p.WaitForExit(limit);
            if(timeout) Stop(p);
            output="";
            if(!Task.WaitAll(new Task[]{stdout,stderr},2000) || timeout) return "超时";
            output=stdout.Result;
            if(output.Length>32768 || stderr.Result.Length>32768) return "输出过多";
            if(p.ExitCode!=0) return "退出码 "+p.ExitCode+"\r\n"+stderr.Result;
            return null;
        }
    }
    static string Normalize(string s) {
        return string.Join(" ",s.Split((char[])null,StringSplitOptions.RemoveEmptyEntries));
    }
    public static string Check(Problem q,string file) {
        string dir=Path.Combine(Path.GetTempPath(),"MiniJudge-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try {
            File.WriteAllText(Path.Combine(dir,"main.c"),file);
            string output;
            string error=Run(dir,Bin+@"\gcc.exe","-std=c99 -O2 main.c -o answer.exe -lm","",30000,out output);
            if(error!=null) return "CE  编译失败  ·  main.c 是当前代码的副本\r\n"+error;
            int passed=0;
            string first="";
            for(int i=0;i<q.Cases.Length;i+=2) {
                string input=q.Cases[i], expected=q.Cases[i+1];
                error=Run(dir,Path.Combine(dir,"answer.exe"),"",input,2000,out output);
                if(error==null && Normalize(output)==Normalize(expected)) { passed++; continue; }
                if(first.Length==0) {
                    string reason=error==null?"WA  答案错误":error=="超时"?"TLE  运行超时":"RE  运行错误  "+error;
                    first=reason+"  ·  测试点 "+(i/2+1)+"\r\n输入："+input+"\r\n期望："+expected+
                        "\r\n实际："+(output.Length==0?"（无输出）":output.Substring(0,Math.Min(output.Length,600)));
                }
                if(error!=null) return first+"\r\n遇到运行异常，已停止后续测试。";
            }
            return (first==""?"AC  全部通过":first)+"\r\n通过 "+passed+" / "+q.Cases.Length/2+" 个测试点";
        } finally {
            try { Directory.Delete(dir,true); } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
    }





    static Color C(int n){return Color.FromArgb(255,(n>>16)&255,(n>>8)&255,n&255);}
    static readonly Color Ink=C(0x182039),Sub=C(0x66728B),Soft=C(0x8490A7),Brand=C(0x5145DC),
        Tint=C(0xEEEDFF),Paper=Color.White,Bg=C(0xF5F7FB),Edge=C(0xE2E6EF),
        Dark=C(0x192137),Green=C(0x078362),Red=C(0xC24141);
    static readonly System.Collections.Generic.Dictionary<string,Font> fonts=new System.Collections.Generic.Dictionary<string,Font>();
    static Font Face(int size,bool bold=false,string family="Microsoft YaHei UI"){
        string key=family+size+bold;
        Font f;
        if(!fonts.TryGetValue(key,out f)) fonts[key]=f=new Font(family,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        return f;
    }
    static void Box(Graphics g,Color color,int x,int y,int w,int h,int r=0,Color stroke=default(Color)){
        if(w<=0||h<=0)return;
        using(var brush=new SolidBrush(color)){
            if(r==0){g.FillRectangle(brush,x,y,w,h);return;}
            int d=Math.Min(r*2,Math.Min(w-1,h-1));
            using(var p=new System.Drawing.Drawing2D.GraphicsPath()){
                p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d-1,y,d,d,270,90);
                p.AddArc(x+w-d-1,y+h-d-1,d,d,0,90);p.AddArc(x,y+h-d-1,d,d,90,90);p.CloseFigure();
                g.FillPath(brush,p);
                if(!stroke.IsEmpty)using(var pen=new Pen(stroke))g.DrawPath(pen,p);
            }
        }
    }
    static void Txt(Graphics g,string s,int x,int y,int w,int h,int size,Color color,bool bold=false,int align=0,string family="Microsoft YaHei UI"){
        var opt=TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis;
        if(align==1)opt|=TextFormatFlags.HorizontalCenter;
        if(align==2)opt|=TextFormatFlags.Right;
        TextRenderer.DrawText(g,s,Face(size,bold,family),new Rectangle(x,y,w,h),color,opt);
    }
    static void Glyph(Graphics g,string s,int x,int y,int size,Color color){
        Txt(g,s,x-15,y-15,30,30,size,color,false,1,"Segoe MDL2 Assets");
    }
    static void Card(Graphics g,int x,int y,int w,int h){
        Box(g,C(0xEDF0F6),x,y+3,w,h,15);
        Box(g,Paper,x,y,w,h,15,Edge);
    }
    class Key:Button{
        public Action<Graphics,bool> Draw;
        bool over;
        public Key(){
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
            Cursor=Cursors.Hand; FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;
        }
        protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);over=true;Invalidate();}
        protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);over=false;Invalidate();}
        protected override void OnPaint(PaintEventArgs e){
            var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(BackColor);Draw(g,Enabled && over);
            if(Focused && ShowFocusCues && TabStop)Box(g,Brand,2,Height/2-8,3,16,1);
        }
    }
    Key AddKey(string name,Color bg,EventHandler handler,Action<Graphics,bool> paint){
        var k=new Key{AccessibleName=name,BackColor=bg,Draw=paint};
        k.Click+=handler; Controls.Add(k);return k;
    }
    Key[] tabs=new Key[PaperA.Length];
    bool[] done=new bool[PaperA.Length];
    Key open,submit,copy,prev,next;
    TextBox answer;
    TextBox[] blanks=new TextBox[2];
    string FillText(){return blanks[0].Text+"\n"+blanks[1].Text;}
    TextBox details;
    int current,score,count,side,left,wide,right,rw,top,bottom,split,codeY,row;
    int[] sections=new int[3];
    bool busy,changing,copied;
    string fileStatus="",result="",lastSource="";
    System.Windows.Forms.Timer revert=new System.Windows.Forms.Timer{Interval=1400};
    Problem Q {get{return Problems[current];}}
    string PathOf(Problem q) {return Path.Combine(Folder,q.Id+(q.Inline?".txt":".c"));}
    string Saved(Problem q) {return File.Exists(PathOf(q))?File.ReadAllText(PathOf(q)):"";}
    string Mark(Problem q) {return Path.Combine(Folder,q.Id+".pass");}
    void Scores(){
        fileStatus=File.Exists(PathOf(Q))?"上次保存  "+File.GetLastWriteTime(PathOf(Q)).ToString("MM-dd  HH:mm"):"打开后创建源文件";
        score=count=0;
        for(int i=0;i<tabs.Length;i++){
            var q=Problems[i];
            bool graded=File.Exists(Mark(q)) && File.ReadAllText(Mark(q))==Saved(q);
            done[i]=graded;
            if(done[i]){score+=q.Points;count++;}
            tabs[i].Invalidate();
        }
        Invalidate();
    }
    void Nav(Graphics g,bool hover,int i){
        var b=tabs[i];int w=b.Width,h=b.Height;
        bool active=i==current;
        if(active||hover)Box(g,active?Tint:Bg,0,0,w,h,9);
        Color fg=active?Brand:Ink;
        if(done[i])Glyph(g,"\uE73E",24,h/2,17,Green);
        else Txt(g,(i+1).ToString("00"),w<221?5:10,0,29,h,14,active?Brand:Soft,true,1,"Segoe UI");
        Txt(g,Problems[i].Name,w<221?39:48,0,w<221?w-86:w-102,h,w<221?14:15,fg,active);
        Txt(g,Problems[i].Points+" 分",w-(w<221?50:58),0,44,h,13,active?Brand:Sub,false,2);
    }
    Key Arrow(int delta){
        Key b=null;
        b=AddKey(delta<0?"上一题":"下一题",Bg,delegate{Navigate(current+delta);},delegate(Graphics g,bool hover){
            Box(g,hover?Tint:Paper,0,0,36,36,9,hover?Brand:Edge);
            Glyph(g,delta<0?"\uE76B":"\uE76C",18,18,14,b.Enabled?Ink:C(0xC8CCDA));
        });return b;
    }

    Key minimize,zoom,exit;
    Key CaptionKey(int action,string name){
        var k=AddKey(name,Paper,delegate{
            if(action==2) Close();
            else if(action==0) WindowState=FormWindowState.Minimized;
            else ToggleSize();
        },delegate(Graphics g,bool hot){
            Color bg=hot?(action==2?C(0xFFE3E6):Tint):C(0xF4F6FA);
            Color fg=hot?(action==2?C(0xCF2842):Brand):C(0x46526B);
            Box(g,bg,0,0,36,36,10);
            using(var p=new Pen(fg,1.6f)){
                p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round;
                if(action==0)g.DrawLine(p,12,18,23,18);
                if(action==1){
                    if(WindowState==FormWindowState.Maximized){
                        g.DrawLines(p,new Point[]{new Point(14,12),new Point(14,10),new Point(25,10),new Point(25,21),new Point(23,21)});
                        g.DrawRectangle(p,11,14,10,10);
                    }else g.DrawRectangle(p,12,12,11,11);
                }
                if(action==2){g.DrawLine(p,12,12,23,23);g.DrawLine(p,23,12,12,23);}
            }
        });
        k.TabStop=false;return k;
    }
    void ToggleSize(){
        if(WindowState==FormWindowState.Maximized)WindowState=FormWindowState.Normal;
        else{MaximizedBounds=Screen.FromControl(this).WorkingArea;WindowState=FormWindowState.Maximized;}
    }
    protected override void WndProc(ref Message m){
        const int Hit=0x84,DoubleClick=0xA3;
        if(m.Msg==DoubleClick && m.WParam.ToInt32()==2){ToggleSize();m.Result=IntPtr.Zero;return;}
        base.WndProc(ref m);
        if(m.Msg!=Hit||m.Result.ToInt32()!=1)return;
        int packed=unchecked((int)m.LParam.ToInt64());
        var pt=PointToClient(new Point((short)packed,(short)(packed>>16)));
        int code=pt.Y<74?2:1;
        if(WindowState==FormWindowState.Normal){
            bool l=pt.X<7,r=pt.X>=ClientSize.Width-7,t=pt.Y<7,b=pt.Y>=ClientSize.Height-7;
            if(t)code=l?13:r?14:12;
            else if(b)code=l?16:r?17:15;
            else if(l)code=10;
            else if(r)code=11;
        }
        m.Result=(IntPtr)code;
    }
    protected override void OnHandleCreated(EventArgs e){
        base.OnHandleCreated(e);
        try{int corner=2;DwmSetWindowAttribute(Handle,33,ref corner,4);}catch(DllNotFoundException){}
    }
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr handle,int attribute,ref int value,int size);
    public Judge(){
        FormBorderStyle=FormBorderStyle.None;
        Directory.CreateDirectory(Folder);
        Text="C语言本地评测系统   ·   期末模拟卷 A";
        StartPosition=FormStartPosition.CenterScreen; BackColor=Bg;DoubleBuffered=true;
        SetStyle(ControlStyles.ResizeRedraw,true);
        var area=Screen.PrimaryScreen.WorkingArea;
        MinimumSize=SizeFromClientSize(new Size(1060,638));
        ClientSize=new Size(Math.Min(1300,area.Width-50),Math.Min(810,area.Height-80));
        for(int i=0;i<tabs.Length;i++){
            int k=i;tabs[i]=AddKey(Problems[i].Name,Paper,delegate{Navigate(k);},(g,h)=>Nav(g,h,k));
        }
        paperKeys[0]=PaperButton(0);paperKeys[1]=PaperButton(1);
        minimize=CaptionKey(0,"最小化");zoom=CaptionKey(1,"最大化");exit=CaptionKey(2,"关闭");
        prev=Arrow(-1);next=Arrow(1);
        copy=AddKey("复制代码或样例输入",Dark,delegate{
            try{Clipboard.SetText((Q.Inline?Q.Code:Q.Cases[0]).Replace("\n","\r\n"));copied=true;revert.Stop();revert.Start();copy.Invalidate();}
            catch(Exception ex){Display(ex.Message);}
        },delegate(Graphics g,bool h){
            bool light=copy.BackColor==Paper;
            if(h)Box(g,light?Tint:C(0x35405B),0,0,copy.Width,30,6);
            var c=light?Brand:copied?C(0x75E4BF):C(0xBBC6DE);
            Glyph(g,copied?"\uE73E":"\uE8C8",16,15,14,c);
            Txt(g,copied?"已复制":Q.Inline?"复制代码":"复制输入",30,0,62,30,13,c);
        });
        revert.Tick+=delegate{copied=false;copy.Invalidate();revert.Stop();};
        answer=new TextBox{Multiline=true,BorderStyle=BorderStyle.None,BackColor=C(0xFAFBFE),ForeColor=Ink,
            Font=Face(18,false,"Cascadia Mono"),AccessibleName="程序输出",AcceptsReturn=true};
        Controls.Add(answer);
        answer.GotFocus+=delegate{Invalidate();};answer.LostFocus+=delegate{Invalidate();};
        answer.TextChanged+=delegate{
            if(changing||!Q.Reading)return;
            try{File.WriteAllText(PathOf(Q),answer.Text);RefreshStatus();}
            catch(Exception ex){Display(ex.Message);}
        };
        for(int i=0;i<2;i++){
            var b=new TextBox{BorderStyle=BorderStyle.None,BackColor=answer.BackColor,ForeColor=Ink,Font=Face(18,false,"Cascadia Mono"),MaxLength=150};
            b.GotFocus+=delegate{Invalidate();};b.LostFocus+=delegate{Invalidate();};
            b.TextChanged+=delegate{
                if(changing||!Q.Fill)return;
                try{File.WriteAllText(PathOf(Q),FillText());RefreshStatus();}
                catch(Exception ex){Display(ex.Message);}
            };
            blanks[i]=b;Controls.Add(b);
        }
        open=AddKey("用 Dev-C++ 打开",Paper,delegate{OpenFile();},delegate(Graphics g,bool h){
            Box(g,h?Tint:Paper,0,0,open.Width,open.Height,9,C(0xC8C7F8));
            Glyph(g,"\uE8A7",open.Width/2-75,open.Height/2,16,Brand);
            Txt(g,"用 Dev-C++ 打开",18,0,open.Width-18,open.Height,15,Brand,true,1);
        });
        submit=AddKey("提交评测",Paper,Submit,delegate(Graphics g,bool h){
            Box(g,busy?Soft:h?C(0x4136BF):Brand,0,0,submit.Width,submit.Height,9);
            if(!busy)Glyph(g,"\uE768",submit.Width/2-42,submit.Height/2,16,Paper);
            Txt(g,busy?"评测中…":Q.Reading?"提交答案":"提交评测",busy?0:20,0,submit.Width-(busy?0:20),submit.Height,16,Paper,true,1);
        });
        details=new TextBox{Multiline=true,BorderStyle=BorderStyle.None,ReadOnly=true,BackColor=Paper,Font=Face(15),
            ForeColor=Sub,ScrollBars=ScrollBars.None,AccessibleName="评测详情"};
        Controls.Add(details);
        Activated+=delegate{
            if(!busy && !changing){
                try{if(lastSource!=Saved(Q))RefreshStatus();else Scores();}
                catch(Exception ex){Display(ex.Message);}
            }
        };
        Resize+=delegate{Arrange();};
        ShowQuestion(0);
    }
    void Arrange(){
        if(WindowState==FormWindowState.Minimized)return;
        int w=ClientSize.Width,h=ClientSize.Height;
        minimize.SetBounds(w-148,19,36,36);zoom.SetBounds(w-104,19,36,36);exit.SetBounds(w-60,19,36,36);
        zoom.AccessibleName=WindowState==FormWindowState.Maximized?"还原":"最大化";
        side=Math.Min(270,w/5);left=side+26;rw=Math.Min(394,Math.Max(298,(w-side)/3));
        right=w-rw-26;wide=right-left-22;top=100;bottom=h-26;
        split=top+Math.Min(356,(bottom-top)*53/100);
        row=Math.Min(53,(h-286)/Problems.Length);
        int y=94;
        for(int i=0,k=0;i<tabs.Length;i++){
            if(i==0||i==2||i==4){if(i>0)y+=12;sections[k++]=y;y+=34;}
            tabs[i].SetBounds(13,y,side-26,row-3);y+=row;
        }
        prev.SetBounds(left+wide-80,top+1,36,36);next.SetBounds(left+wide-36,top+1,36,36);
        bool sample=!Q.Inline;
        int dh=TextRenderer.MeasureText(Q.Description,Face(16),new Size(wide,500),TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.WordBreak).Height;
        codeY=top+69+dh;
        copy.BackColor=sample?Paper:Dark;
        copy.SetBounds(left+wide-106,codeY+(sample?12:9),94,30);
        answer.SetBounds(right+34,top+85,rw-68,split-top-203);
        for(int i=0;i<2;i++){
            int gap=Math.Min(82,(split-top-169)/2);
            blanks[i].SetBounds(right+96,top+70+i*gap+(gap-31)/2,rw-131,24);
        }
        open.SetBounds(right+22,split-133,rw-44,46);
        submit.SetBounds(right+22,split-69,rw-44,47);
        details.SetBounds(right+24,split+143,rw-48,Math.Max(38,bottom-split-164));FitDetails();
        Invalidate(true);
    }

    void Header(Graphics g){
        int w=ClientSize.Width,h=ClientSize.Height;
        Box(g,Paper,0,0,w,74);Box(g,Paper,0,74,side,h-74);
        Box(g,Edge,0,73,w,1);Box(g,Edge,side-1,74,1,h-74);
        Box(g,Brand,24,16,42,42,12);
        Txt(g,"</>",24,15,42,42,18,Paper,true,1,"Cascadia Mono");
        Txt(g,"C语言本地评测系统",78,0,169,74,18,Ink,true);
        Box(g,Edge,248,25,1,24);

        Box(g,Edge,w-171,20,1,34);
        w-=171;
        int px=w-430;
        Txt(g,"已通过",px,11,96,28,14,Sub);
        Txt(g,count+" / "+Problems.Length,px+120,11,66,28,15,Ink,true,2,"Segoe UI");
        int step=189/Problems.Length; for(int i=0;i<Problems.Length;i++)Box(g,i<count?Brand:C(0xE6E8F3),px+i*step,45,step-4,6,3);
        Box(g,Edge,w-214,19,1,36);
        Txt(g,"当前得分",w-190,0,70,74,14,Sub);
        Txt(g,score.ToString(),w-126,-2,55,74,29,Brand,true,2,"Segoe UI");
        Txt(g,"/ 100",w-64,4,60,74,15,Sub,false,0,"Segoe UI");
        string[] labels={"程序阅读","程序填空","程序设计"};
        string[] icons={"\uE8F1","\uE70F","\uE943"};
        for(int i=0;i<3;i++){
            int y=sections[i];
            Glyph(g,icons[i],32,y+15,16,Sub);
            Txt(g,labels[i],49,y,100,30,14,Sub,true);
            Txt(g,(i==2?Problems.Length-4:2)+" 题",side-75,y,46,30,13,Soft,false,2);
        }
        Box(g,Edge,23,h-60,side-46,1);
        Glyph(g,"\uE823",32,h-31,15,Sub);Txt(g,"2 秒 / 测试点",48,h-48,110,34,13,Sub);
        Txt(g,"C99",side-75,h-48,48,34,14,Sub,true,2,"Cascadia Mono");
    }
    static readonly System.Text.RegularExpressions.Regex Tokens=new System.Text.RegularExpressions.Regex(
        @"(/\*.*?\*/|//.*|""[^""]*""|<stdio.h>|#include|\b\w+\b|\s+|.)");
    void Code(Graphics g){
        int x=left,y=codeY,w=wide,h=bottom-y;
        int foot=Q.Fill?52:0;
        Box(g,Dark,x,y,w,h,14);
        Glyph(g,"\uE943",x+28,y+24,17,C(0xA5B4FF));
        Txt(g,Q.Id+".c",x+46,y,w-160,48,14,C(0xE0E5F6),true);
        Box(g,C(0x303951),x,y+48,w,1);
        string[] lines=Q.Code.Split('\n');
        int line=Math.Min(31,(h-61-foot)/lines.Length);
        int size=Math.Min(w<540?15:17,Math.Max(13,line-3));
        int cell=TextRenderer.MeasureText(g,"M",Face(size,false,"Cascadia Mono"),new Size(100,100),TextFormatFlags.NoPadding).Width;
        int max=0;foreach(var s in lines)max=Math.Max(max,s.Length);
        while(cell*max>w-80 && size>11){
            size--;cell=TextRenderer.MeasureText(g,"M",Face(size,false,"Cascadia Mono"),new Size(100,100),TextFormatFlags.NoPadding).Width;
        }
        int yy=y+Math.Min(73,49+(h-49-foot-line*lines.Length)/2);
        for(int i=0;i<lines.Length;i++,yy+=line){
            bool mark=Q.Fill&&lines[i].Contains("__");
            if(mark){Box(g,C(0x3C3540),x,yy,w,line);Box(g,C(0xFFBE68),x,yy,3,line);}
            Txt(g,(i+1).ToString(),x+9,yy,30,line,Math.Min(14,size),mark?C(0xFFCA7D):C(0x7E8CA9),false,2,"Cascadia Mono");
            int xx=x+62;
            foreach(System.Text.RegularExpressions.Match m in Tokens.Matches(lines[i])){
                string s=m.Value;Color col=C(0xDCE6FF);
                if(s=="int"||s=="void"||s=="static"||s=="return"||s=="while"||s=="#include")col=C(0xCEAAFF);
                else if(s.StartsWith("\"")||s.StartsWith("<stdio"))col=C(0x95E5BD);
                else if(char.IsDigit(s[0])||s.StartsWith("/*"))col=C(0xFFC780);
                else if(m.Index+s.Length<lines[i].Length&&lines[i][m.Index+s.Length]=='(')col=C(0x82CAFF);
                if(!char.IsWhiteSpace(s[0]))Txt(g,s,xx,yy,s.Length*cell+5,line,size,col,false,0,"Cascadia Mono");
                xx+=cell*s.Length;
            }
        }
        if(Q.Fill){
            Box(g,C(0x303951),x,bottom-foot,w,1);
            for(int i=0;i<2;i++){
                int pos=x+19+i*w/2;
                Txt(g,i==0?"样例输入":"样例输出",pos,bottom-foot,68,foot,14,C(0xA9B5CF));
                Txt(g,Q.Cases[i],pos+73,bottom-foot,w/2-98,foot,16,Paper,false,0,"Cascadia Mono");
            }
        }
    }
    void Samples(Graphics g){
        int x=left,y=codeY,w=wide;
        int hh=(bottom-y-18)/2;
        for(int i=0;i<2;i++){
            Card(g,x,y,w,hh);
            Glyph(g,i==0?"\uE896":"\uE898",x+28,y+27,16,Brand);
            Txt(g,i==0?"样例输入":"样例输出",x+48,y,w-90,54,16,Ink,true);
            Box(g,Bg,x+18,y+54,w-36,hh-72,9);
            string[] lines=Q.Cases[i].Split('\n');
            int lh=Math.Min(29,(hh-82)/lines.Length);
            for(int j=0;j<lines.Length;j++)
                Txt(g,lines[j],x+36,y+59+j*lh,w-72,lh,Math.Min(17,lh-2),Ink,false,0,"Cascadia Mono");
            y+=hh+18;
        }
    }
    void Workspace(Graphics g){
        int x=left,y=top;
        string title=Q.Name;
        int titleW=TextRenderer.MeasureText(g,title,Face(26,true),new Size(500,50),TextFormatFlags.NoPadding).Width;
        Txt(g,title,x,y,titleW+5,38,26,Ink,true);
        Box(g,Tint,x+titleW+15,y+6,60,27,8);
        Txt(g,Q.Points+" 分",x+titleW+15,y+6,60,27,14,Brand,true,1);
        var flags=TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.WordBreak;
        Font f=Face(16);
        int dh=TextRenderer.MeasureText(g,Q.Description,f,new Size(wide,500),flags).Height;
        TextRenderer.DrawText(g,Q.Description,f,new Rectangle(x,y+51,wide,dh+3),C(0x46526B),flags);
        if(Q.Inline)Code(g);else Samples(g);
    }
    void PanelTitle(Graphics g,string icon,string name,int y){
        Glyph(g,icon,right+31,y+34,19,Brand);
        Txt(g,name,right+51,y+16,rw-80,36,18,Ink,true);
    }
    void Submission(Graphics g){
        int x=right,y=top,w=rw,h=split-y;
        Card(g,x,y,w,h);
        PanelTitle(g,Q.Inline?"\uE70F":"\uE943",Q.Fill?"补全代码":Q.Reading?"我的答案":"我的代码",y);
        if(Q.Fill){
            int gap=Math.Min(82,(h-169)/2);
            for(int i=0;i<2;i++){
                int yy=y+70+i*gap;
                Txt(g,"__"+(i+1)+"__",x+22,yy,71,gap-10,15,Ink,true);
                Box(g,answer.BackColor,x+83,yy,w-105,gap-10,9,blanks[i].Focused?Brand:Edge);
            }
            if(FillText().Trim()!="")Txt(g,"已保存",x+w-100,y+17,77,34,13,Green,false,2);
            Txt(g,"只填表达式，不加分号。共 "+Q.Cases.Length/2+" 组测试",x+23,split-103,w-46,26,13,Sub);
        }else if(Q.Reading){
            if(answer.TextLength>0)Txt(g,"已保存",x+w-100,y+17,77,34,13,Green,false,2);
            Box(g,answer.BackColor,x+22,y+72,w-44,h-177,9,answer.Focused?Brand:C(0xD9DFEA));
            Txt(g,"按原顺序填写，每行一个结果",x+23,split-99,w-46,24,13,Sub);
        }else{
            Box(g,Bg,x+22,y+64,w-44,h-239,9);
            int mid=y+64+(h-239)/2;
            if(h>310){
                mid-=13;
                Txt(g,fileStatus,x+65,mid+12,w-94,24,13,Sub);
            }
            Glyph(g,"\uE8A5",x+45,mid,19,Brand);
            Txt(g,Q.Id+".c",x+65,mid-17,w-100,34,16,Ink,true,0,"Cascadia Mono");
            Txt(g,"在 Dev-C++ 中按 Ctrl + S 保存后提交",x+22,split-173,w-44,35,13,Sub);
        }
        y=split+20;h=bottom-y;
        Card(g,x,y,w,h);
        PanelTitle(g,"\uE9D9","评测结果",y);
        Box(g,Edge,x+22,y+63,w-44,1);
        if(result==""){
            int mid=y+64+(h-64)/2;
            Box(g,Tint,x+w/2-27,mid-51,54,54,18);
            Glyph(g,busy?"\uE895":"\uE9F9",x+w/2,mid-24,26,Brand);
            Txt(g,busy?"正在评测":"等待提交",x,mid+13,w,26,16,Ink,true,1);
            Txt(g,busy?"请稍候":"提交后在这里查看结果",x,mid+42,w,23,14,Sub,false,1);
        }else{
            bool ok=result.StartsWith("AC");
            Box(g,ok?C(0xE5F8F0):C(0xFFF0EF),x+21,y+76,w-42,38,8);
            Glyph(g,ok?"\uE73E":"\uE7BA",x+41,y+95,15,ok?Green:Red);
            Txt(g,result.StartsWith("CE")?"CE  编译失败":result.IndexOf('\n')<0&&result.Length>12?"请检查提交内容":result.Split('\n')[0].Trim(),x+59,y+76,w-92,38,15,ok?Green:Red,true);
        }
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        if(submit==null||wide<1)return;
        var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Header(g);Workspace(g);Submission(g);
        if(WindowState==FormWindowState.Normal)using(var border=new Pen(C(0xDBDFE9)))g.DrawRectangle(border,0,0,ClientSize.Width-1,ClientSize.Height-1);
    }

    void FitDetails(){
        details.ScrollBars=TextRenderer.MeasureText(details.Text,details.Font,new Size(details.Width-6,50000),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height>details.Height-3?ScrollBars.Vertical:ScrollBars.None;
    }
    void Display(string text){
        result=text;
        int idx=text.IndexOf('\n');
        details.Text=(idx<0?text:text.StartsWith("CE")?"main.c 是当前代码的副本。\n"+text.Substring(idx+1):text.Substring(idx+1)).Replace("\r","").Replace("\n","\r\n");
        FitDetails();
        details.Visible=text.Length>0 && (idx>=0||text.Length>12);
        details.Select(0,0);details.ScrollToCaret();Invalidate();
    }
    void RefreshStatus(){
        Scores();lastSource=Saved(Q);
        Display(done[current]?"AC  "+(Q.Reading?"回答正确":"全部通过")+"\n"+(Q.Reading?Q.Cases[1]:"通过 "+Q.Cases.Length/2+" 个测试点"):"");
    }
    void Navigate(int i){
        if(busy||i<0||i>=tabs.Length)return;
        ShowQuestion(i);if(!Q.Inline)OpenFile();
    }
    void ShowQuestion(int i){
        current=i;changing=true;copied=false;
        try{
            prev.Enabled=i>0;next.Enabled=i<tabs.Length-1;
            answer.Visible=Q.Reading;open.Visible=!Q.Inline;
            var values=Parts(Q.Fill?Saved(Q):"");
            for(int k=0;k<2;k++){
                blanks[k].Visible=Q.Fill;
                blanks[k].AccessibleName=Q.Fill?"第 "+(k+1)+" 空":"";
                blanks[k].Text=values[k];
            }
            answer.Text=Q.Reading?Saved(Q):"";
            Arrange();RefreshStatus();
        }catch(Exception ex){Display(ex.Message);}
        finally{changing=false;}
    }
    void OpenFile(){
        try{
            if(!File.Exists(PathOf(Q))) File.WriteAllText(PathOf(Q),Q.Code.Replace("\n","\r\n")+"\r\n",Encoding.ASCII);
            Process.Start(Home+@"\devcpp.exe","\""+PathOf(Q)+"\"");
        }catch(Exception e){Display(e.Message);}
    }
    async void Submit(object sender,EventArgs args){
        if(busy)return;
        if(!Q.Inline && !File.Exists(PathOf(Q))){OpenFile();return;}
        busy=true;foreach(var b in blanks)b.Enabled=false;
        foreach(var b in tabs)b.Enabled=false;
        foreach(var b in paperKeys)b.Enabled=false;
        prev.Enabled=next.Enabled=submit.Enabled=open.Enabled=answer.Enabled=false;
        Display("");
        try{
            string src=Q.Fill?FillText():Q.Reading?answer.Text:Saved(Q);
            string message=await Task.Run(()=>Grade(Q,src));
            if(message.StartsWith("AC"))File.WriteAllText(Mark(Q),src);
            else if(File.Exists(Mark(Q)))File.Delete(Mark(Q));
            lastSource=src;
            Display(src!=Saved(Q)?"文件已更新，请重新评测。":message);
            Scores();
        }catch(Exception e){Display(e.Message);}
        finally{
            busy=false;foreach(var b in blanks)b.Enabled=true;
            foreach(var b in tabs)b.Enabled=true;
            foreach(var b in paperKeys)b.Enabled=true;
            prev.Enabled=current>0;next.Enabled=current<tabs.Length-1;
            submit.Enabled=open.Enabled=answer.Enabled=true;
            Invalidate(true);
        }
    }
    [STAThread] static void Main() {
        Application.EnableVisualStyles();
        Application.Run(new Judge());
    }
}
