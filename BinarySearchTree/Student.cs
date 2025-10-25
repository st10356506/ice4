using System;
using System.Collections.Generic;
using System.Linq;

namespace BinarySearchTree
{
    //Represents a student with name and scores
    public class Student
    {
        public string Name { get; set; }
        public int[] Scores { get; set; }

        public Student(string name, int[] scores)
        {
            Name = name;
            Scores = scores;
        }

        public double GetAverageScore()
        {
            if (Scores.Length == 0) return 0;
            return Scores.Average();
        }

        public int GetTotalScore()
        {
            return Scores.Sum();
        }

        public override string ToString()
        {
            return $"{Name}: [{string.Join(", ", Scores)}] (Avg: {GetAverageScore():F2})";
        }
    }

    //Demonstrates jagged arrays for managing student scores
    public class StudentScoreManager
    {
        private Student[][] studentsByGrade;

        public StudentScoreManager()
        {
            //Initialize jagged array for different grades
            studentsByGrade = new Student[4][]; 
        }

        //Adds students to specific grade level
        public void AddStudentsToGrade(int gradeIndex, Student[] students)
        {
            if (gradeIndex < 0 || gradeIndex >= studentsByGrade.Length)
                throw new ArgumentException("Invalid grade index");

            studentsByGrade[gradeIndex] = students;
        }

        // Displays all students organized by grade
        public void DisplayAllStudents()
        {
            Console.WriteLine("=== Student Scores by Grade ===\n");

            for (int grade = 0; grade < studentsByGrade.Length; grade++)
            {
                int actualGrade = grade + 9; // Convert to actual grade number
                Console.WriteLine($"Grade {actualGrade}:");
                
                if (studentsByGrade[grade] == null || studentsByGrade[grade].Length == 0)
                {
                    Console.WriteLine("No students enrolled\n");
                    continue;
                }

                foreach (var student in studentsByGrade[grade])
                {
                    Console.WriteLine($"{student}");
                }
                Console.WriteLine();
            }
        }

        //Finds the top performer across all grades
        public Student? FindTopPerformer()
        {
            Student? topStudent = null;
            double highestAverage = 0;

            foreach (var grade in studentsByGrade)
            {
                if (grade == null) continue;

                foreach (var student in grade)
                {
                    if (student.GetAverageScore() > highestAverage)
                    {
                        highestAverage = student.GetAverageScore();
                        topStudent = student;
                    }
                }
            }

            return topStudent;
        }
        //Calculates average score for a specific grade
        public double GetGradeAverage(int gradeIndex)
        {
            if (gradeIndex < 0 || gradeIndex >= studentsByGrade.Length)
                throw new ArgumentException("Invalid grade index");

            if (studentsByGrade[gradeIndex] == null || studentsByGrade[gradeIndex].Length == 0)
                return 0;

            double totalAverage = 0;
            foreach (var student in studentsByGrade[gradeIndex])
            {
                totalAverage += student.GetAverageScore();
            }

            return totalAverage / studentsByGrade[gradeIndex].Length;
        }

        // Gets statistics for all grades
        public void DisplayGradeStatistics()
        {
            Console.WriteLine("=== Grade Statistics ===\n");

            for (int grade = 0; grade < studentsByGrade.Length; grade++)
            {
                int actualGrade = grade + 9;
                double average = GetGradeAverage(grade);
                int studentCount = studentsByGrade[grade]?.Length ?? 0;

                Console.WriteLine($"Grade {actualGrade}: {studentCount} students, Average Score: {average:F2}");
            }
            Console.WriteLine();
        }

        /// Demonstrates jagged array operations with sample data
        public static void DemonstrateJaggedArray()
        {
            Console.WriteLine("=== Jagged Array Demonstration ===\n");

            var manager = new StudentScoreManager();

            // Sample data for different grades
            Student[] grade9Students = {
                new Student("Thabo", new int[] { 85, 92, 78, 90 }),
                new Student("Bobby", new int[] { 76, 88, 82, 85 }),
                new Student("Handsome", new int[] { 92, 95, 89, 91 })
            };

            Student[] grade10Students = {
                new Student("Simon", new int[] { 88, 85, 90, 87 }),
                new Student("Kate", new int[] { 94, 96, 89, 92 })
            };

            Student[] grade11Students = {
                new Student("Frank", new int[] { 91, 88, 93, 89 }),
                new Student("Taylor", new int[] { 87, 90, 85, 88 }),
                new Student("Anderson", new int[] { 95, 97, 92, 94 }),
                new Student("Ivy", new int[] { 82, 85, 88, 84 })
            };

            Student[] grade12Students = {
                new Student("Jack", new int[] { 96, 94, 98, 95 }),
                new Student("Katlego", new int[] { 89, 91, 87, 90 })
            };

            // Add students to grades
            manager.AddStudentsToGrade(0, grade9Students);
            manager.AddStudentsToGrade(1, grade10Students);
            manager.AddStudentsToGrade(2, grade11Students);
            manager.AddStudentsToGrade(3, grade12Students);

            // Display all students
            manager.DisplayAllStudents();

            // Display statistics
            manager.DisplayGradeStatistics();

            // Find top performer
            var topPerformer = manager.FindTopPerformer();
            Console.WriteLine($"Top Performer: {topPerformer}");
            Console.WriteLine();
        }
    }
}
