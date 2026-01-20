// See https://aka.ms/new-console-template for more information




// students and graded assigments 

// Sophia: 93, 87, 98, 95, 100

// Nicolas: 80, 83, 82, 88, 85

// Zahirah:   84, 96, 73, 85, 79

// Jeong:  90, 92, 98, 100, 97


// should be displayed in this format 

// Student     Grade
// Sophia      94.6  A
// Nicolas     83.6  B
// Zahirah     83.4  B
// Jeong       95.4  A




// initialize variables - graded assignments 
int currentAssignments = 5;

int sophia1 = 93;
int sophia2 = 87;
int sophia3 = 98;
int sophia4 = 95;
int sophia5 = 100;

int nicolas1 = 80;
int nicolas2 = 83;
int nicolas3 = 82;
int nicolas4 = 88;
int nicolas5 = 85;

int zahirah1 = 84;
int zahirah2 = 96;
int zahirah3 = 73;
int zahirah4 = 85;
int zahirah5 = 79;

int jeong1 = 90;
int jeong2 = 92;
int jeong3 = 98;
int jeong4 = 100;
int jeong5 = 97;








// int sophiaSum = 0;
// int nicolasSum = 0;
// int zahirahSum = 0;
// int jeongSum = 0;


int sophiaSum = sophia1 + sophia2 + sophia3 + sophia4 + sophia5;
int nicolasSum = nicolas1 + nicolas2 + nicolas3 + nicolas4 + nicolas5;
int zahirahSum = zahirah1 + zahirah2 + zahirah3 + zahirah4 + zahirah5;
int jeongSum = jeong1 + jeong2 + jeong3 + jeong4 + jeong5;


// decimal sophiaScore;
// decimal nicolasScore;
// decimal zahirahScore;
// decimal jeongScore;

decimal sophiaScore = (decimal) sophiaSum / currentAssignments;
decimal nicolasScore = (decimal) nicolasSum / currentAssignments;
decimal zahirahScore = (decimal) zahirahSum / currentAssignments;
decimal jeongScore = (decimal) jeongSum / currentAssignments;

// Console.WriteLine("Sophia: " + sophiaSum);
// Console.WriteLine("Nicolas: " + nicolasSum);
// Console.WriteLine("Zahirah: " + zahirahSum);
// Console.WriteLine("Jeong: " + jeongSum);




//When you want the result of a division calculation to be a decimal value, either the dividend or divisor must be of type decimal (or both).
//need to apply a technique know as casting to "convert" an integer to a decimal.need to apply a technique know as casting to "convert" an integer to a decimal.
// truncate means to cut short  


// 97 - 100    A+
// 93 - 96     A
// 90 - 92     A-
// 87 - 89     B+
// 83 - 86     B



Console.WriteLine("Student Grade\n");


// Tab stop locations are set at four-character intervals,  will advance to the next tab stop location
// If you have a string of five characters followed by a tab escape sequence, the escape sequence will advance to the tab stop at the eight-character location,
// baisically goes by four, so if you have for cahracters it will give your four spaces afterwards
// but if you have 3 characters it will on give you one space. since it will equal four and it goes by four. 
//so if you have 8 characters it will give you four spaces/ but if 7 characters will give you one. since it goes by 4s and 8/ 4 is two sets 
Console.WriteLine("Student\t\tGrade\n");
Console.WriteLine("Sophia:\t\t" + sophiaScore + "\tA");
Console.WriteLine("Nicolas:\t" + nicolasScore + "\tB");
Console.WriteLine("Zahirah:\t" + zahirahScore + "\tB");
Console.WriteLine("Jeong:\t\t" + jeongScore + "\tA");




// setup
//Create variables to store the sum
//Create variables to store the average
//Format the console output 
