namespace Romanos;
public static class ConversorRomano{
public static string NaturalARomano(int n){var v=new (int,string)[]{(1000,"M"),(900,"CM"),(500,"D"),(400,"CD"),(100,"C"),(90,"XC"),(50,"L"),(40,"XL"),(10,"X"),(9,"IX"),(5,"V"),(4,"IV"),(1,"I")};string r="";foreach(var x in v){while(n>=x.Item1){r+=x.Item2;n-=x.Item1;}}return r;}
public static int RomanoANatural(string s){var d=new Dictionary<char,int>{{'I',1},{'V',5},{'X',10},{'L',50},{'C',100},{'D',500},{'M',1000}};int t=0,a=0;for(int i=s.Length-1;i>=0;i--){int c=d[s[i]];t+=c<a?-c:c;a=c;}return t;}}