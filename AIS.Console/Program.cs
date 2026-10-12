using AIS.Core;

Console.WriteLine("Hello, World!");

string testPassport = "P<RUSRUSAK<<ILYA<<<<<<<<<<<<<<<<<<<<<<<<<<<<\n1234567897RUS0709048M2908270<<<<<<<<<<<<<<00";
string[] mrzLines = testPassport.Split('\n');

Passport passport = Passport.ParseMRZ_TD3(mrzLines[0], mrzLines[1]);
Console.WriteLine($"Type: {passport.Type}");