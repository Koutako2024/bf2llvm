using System.Text;

string inputFilename = "in.bf";
string outputFilename = "out.ll";
if (0 < args.Length)
{
    if (args[0] == "-o")
    {
        if (args.Length <= 1)
        {
            Console.Error.WriteLine("You must give outputFilename after \"-o\".");
            Environment.Exit(12);
        }
        outputFilename = args[1];
        if (2 < args.Length) inputFilename = args[2];
    }
    else
    {
        inputFilename = args[0];
        if (1 < args.Length && args[1] == "-o")
        {
            if (args.Length <= 2)
            {
                Console.Error.WriteLine("You must give outputFilename after \"-o\".");
                Environment.Exit(25);
            }
            outputFilename = args[2];
        }
    }
}

string bf = File.ReadAllText(inputFilename);

string pre = """
declare i32 @putchar(i32)
declare i32 @getchar()

define i32 @main() {
entry:
  %ptr = alloca ptr
  %tape = alloca [30000 x i8]

  %tape_start = getelementptr [30000 x i8], ptr %tape, i32 0, i32 0
  store ptr %tape_start, ptr %ptr
""";

string suf = """
  ret i32 0
}

""";

StringBuilder output = new(pre);

int pcnt = 0, vcnt = 0, loopcnt = 0;
List<int> loop_stack = [];
for (int i = 0; i < bf.Length; i++)
{
    switch (bf[i])
    {
        case '+':
            output.Append($"""

  ; + ({i})
  %p{pcnt} = load ptr, ptr %ptr
  %v{vcnt} = load i8, ptr %p{pcnt}
  %v{vcnt + 1} = add i8 %v{vcnt}, 1
  store i8 %v{vcnt + 1}, ptr %p{pcnt}
""");
            pcnt++;
            vcnt += 2;
            break;

        case '-':
            output.Append($"""

  ; - ({i})
  %p{pcnt} = load ptr, ptr %ptr
  %v{vcnt} = load i8, ptr %p{pcnt}
  %v{vcnt + 1} = sub i8 %v{vcnt}, 1
  store i8 %v{vcnt + 1}, ptr %p{pcnt}

""");
            pcnt++;
            vcnt += 2;
            break;

        case '>':
            output.Append($"""

  ; > ({i})  
  %p{pcnt} = load ptr, ptr %ptr
  %p{pcnt + 1} = getelementptr i8, ptr %p{pcnt}, i32 1
  store ptr %p{pcnt + 1}, ptr %ptr

""");
            pcnt += 2;
            break;

        case '<':
            output.Append($"""

  ; < ({i})
  %p{pcnt} = load ptr, ptr %ptr
  %p{pcnt + 1} = getelementptr i8, ptr %p{pcnt}, i32 -1
  store ptr %p{pcnt + 1}, ptr %ptr

""");
            pcnt += 2;
            break;

        case ',':
            output.Append($"""

  ; , ({i})
  %p{pcnt} = load ptr, ptr %ptr
  %v{vcnt} = call i32 @getchar()
  %v{vcnt + 1} = trunc i32 %v{vcnt} to i8
  store i8 %v{vcnt + 1}, ptr %p{pcnt}

""");
            pcnt++;
            vcnt += 2;
            break;

        case '.':
            output.Append($"""

  ; . ({i})
  %p{pcnt} = load ptr, ptr %ptr
  %v{vcnt} = load i8, ptr %p{pcnt}
  %v{vcnt + 1} = zext i8 %v{vcnt} to i32
  call i32 @putchar(i32 %v{vcnt + 1})

""");
            pcnt++;
            vcnt += 2;
            break;

        case '[':
            output.Append($"""

  ; [ ({i})
  
  br label %loop_cond{loopcnt}

  loop_cond{loopcnt}:
    %p{pcnt} = load ptr, ptr %ptr
    %v{vcnt} = load i8, ptr %p{pcnt}
    %v{vcnt + 1} = icmp eq i8 %v{vcnt}, 0
    br i1 %v{vcnt + 1}, label %loop_end{loopcnt}, label %loop_body{loopcnt}

  loop_body{loopcnt}:

""");
            pcnt++;
            vcnt += 2;
            loop_stack.Add(loopcnt);
            loopcnt++;
            break;

        case ']':
            output.Append($"""

    ; ] ({i})
    br label %loop_cond{loop_stack.Last()}

  loop_end{loop_stack.Last()}:

""");
            loop_stack.RemoveAt(loop_stack.Count - 1);
            break;
    }
}


output.Append(suf);

string outputString = output.ToString();
File.WriteAllText(outputFilename, outputString);
