using LectureSubscriptions;

var professor = new Professor();
for (int student = 0; student < 7; student++)
    professor.Subscribe(new Student(Console.Out));

professor.DeliverLecture("abcdefghijklmnopqrstuvwxyz");
