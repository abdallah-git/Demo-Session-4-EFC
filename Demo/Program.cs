using Demo.Data;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using Companyyydbcontext dbcontext = new Companyyydbcontext();



            Department department01 = new Department() { Deptname = "Hr", DateOfcreation = new DateOnly(2024, 4, 22) };
            dbcontext.Set<Department>().Add(department01);
            dbcontext.SaveChanges();

            List<Department> departments = new List<Department>()
            {
                new Department(){Deptname="It",DateOfcreation =new DateOnly(2024,7,5)},
                   new Department(){Deptname="dev",DateOfcreation =new DateOnly(2024,1,15)},

            };

            dbcontext.Set<Department>().AddRange(departments);
            dbcontext.SaveChanges();




            #region dataseddind
            //bool flag = Companydataseddingofempolyees.Datasedding(dbcontext); 
            //if (flag)
            //{
            //    Console.WriteLine(
            //        "domne");
            //}
            //else
            //{
            //    Console.WriteLine("not finish");
            //}
            #endregion




            #region Related data loading 
           #region Eagerloading
            //var emp01 = dbcontext.empolyees.
            //    Include(e => e.empoloyeedepartment).
            //    ThenInclude(d=>d.Floor) .

            //    Include(e=>e.managedepartment).ThenInclude(d=>d.Floor) 

            //   .FirstOrDefault(e => e.EmpID == 7);
            //if (emp01 is not null)
            //{
            //    Console.WriteLine($"empolyee name =  {emp01.EmpID}");
            //    Console.WriteLine($"empolyee name =  {emp01.foreignkey}");
            //    Console.WriteLine($"empolyeed name =  {emp01.empoloyeedepartment.Deptname}");
            //    Console.WriteLine($"empolyeem name =  {emp01.managedepartment.Deptname}");
            //    Console.WriteLine($"empolyee name =  {emp01.empoloyeedepartment}");
            //    Console.WriteLine($"floor name =  {emp01.empoloyeedepartment.Floor.Name}");







            // }
            #endregion


           #region explict loading 


            #region example01

            var emp01 = dbcontext.empolyees
               .FirstOrDefault(e => e.EmpID == 7);
            if (emp01 is not null)
            {
                Console.WriteLine($"empolyee name =  {emp01.EmpID}");
                Console.WriteLine($"empolyee name =  {emp01.foreignkey}");
                dbcontext.Entry(emp01).Reference(e => e.empoloyeedepartment).Load(); 
                Console.WriteLine($"empolyeed name =  {emp01.empoloyeedepartment.Deptname}");



                #endregion



                #region example02
                //var department0 = dbcontext.Set<Department>().FirstOrDefault(d => d.DeptId == 30); 
                //if (department0 is not null )
                //{
                //    dbcontext.Entry(department0).Collection(d => d.Empolyees).Query().Where(e => e.Age > 25).Load();
                //    Console.WriteLine($"empolyees name = {department0.Empolyees}");
                //    foreach (var item in department0.Empolyees)
                //    {
                //        Console.WriteLine(item);
                //    }
                //}




                #endregion





                #endregion


           #region inner join 


                //var result = dbcontext.Set<Department>().Join(dbcontext.empolyees,
                //                                              d => d.DeptId,
                //                                              e => e.foreignkey,
                //                                              (d, e) => new
                //                                              {
                //                                                  departmentname = d.Deptname,
                //                                                  departmentid = d.DeptId,
                //                                                  empolyeename = e.Empname,
                //                                                  epolyeeid = e.EmpID


                //                                              });


                //result = from d in dbcontext.Set<Department>()
                //         join e in dbcontext.empolyees
                //         on d.DeptId equals e.foreignkey
                //         select new
                //         {
                //             departmentname = d.Deptname,
                //             departmentid = d.DeptId,
                //             empolyeename = e.Empname,
                //             epolyeeid = e.EmpID
                //         };






                //var result2 = dbcontext.empolyees.Join(dbcontext.Set<Department>(),
                //                                              e =>e.EmpID,
                //                                              d=>d.Managefk,
                //                                              (e, d) => new
                //                                              {
                //                                                  departmentname = d.Deptname,
                //                                                  departmentid = d.DeptId,
                //                                                  empolyeename = e.Empname,
                //                                                  epolyeeid = e.EmpID


                //                                              });


                //result2 = from e in dbcontext.empolyees 
                //         join d in dbcontext.Set<Department>()
                //         on e.EmpID equals d.Managefk
                //         select new
                //         {
                //             departmentname = d.Deptname,
                //             departmentid = d.DeptId,
                //             empolyeename = e.Empname,
                //             epolyeeid = e.EmpID
                //         };







                #endregion


           #region Groupjoin - leftjoin 





                var result = dbcontext.Set<Department>().GroupJoin(dbcontext.empolyees,
                                                              d => d.DeptId,
                                                              e => e.foreignkey,
                                                              (d, empolyees) => new
                                                              {
                                                                  department = d , 
                                                                  empolyee = empolyees

                                                              }).Where(r=>r.empolyee.Count()>2);


                //result = from d in dbcontext.Set<Department>()
                //         join e in dbcontext.empolyees
                //         on d.DeptId equals e.foreignkey into groups
                //         select new
                //         {
                //             deparment = d,
                //            Empolyees = groups 
                //         }; 


                foreach (var item in result)
                {
                    Console.WriteLine($"departmentid = {item.department.DeptId}, " +
                        $"departname = {item.department.Deptname}");
                    foreach (var x in item.empolyee)
                    {
                        Console.WriteLine($"{ x.Empname}");
                        
                    }
                }







                #endregion


           #region left join 

                //var resultt = dbcontext.Set<Department>().LeftJoin(dbcontext.empolyees,
                //                                              d => d.DeptId,
                //                                              e => e.foreignkey,
                //                                              (d, e) => new
                //                                              {
                //                                                  departmentname = d.Deptname,
                //                                                  departmentid = d.DeptId,
                //                                                  empolyeename = e.Empname,
                //                                                  epolyeeid = e.EmpID


                //                                              });
                // this is not supported 

                var resultt = dbcontext.Set<Department>().GroupJoin(dbcontext.empolyees,
                                                             d => d.DeptId,
                                                             e => e.foreignkey,
                                                             (d, empolyees) => new
                                                             {
                                                                 department = d,
                                                                 empolyee = empolyees

                                                             }).Select(r=>r.department);

                // not happend join 


                //var resulttt = dbcontext.Set<Department>().GroupJoin(dbcontext.empolyees,
                //                                             d => d.DeptId,
                //                                             e => e.foreignkey,
                //                                             (d, empolyees) => new
                //                                             {
                //                                                 department = d,
                //                                                 empolyee = empolyees

                //                                             }).SelectMany(r => r.empolyee.DefaultIfEmpty(),
                //                                             (r,Empolyee)=>new
                //                                             {
                //                                                 departmentid = r.department.DeptId , 
                //                                                 departmenname = r.department.Deptname,
                //                                                 empname = r.empolyee.First().Empname
                //                                             };



                //result = from d in dbcontext.Set<Department>()
                //         join e in dbcontext.empolyees
                //         on d.DeptId equals e.foreignkey
                //         select new
                //         {
                //             departmentname = d.Deptname,
                //             departmentid = d.DeptId,
                //             empolyeename = e.Empname,
                //             epolyeeid = e.EmpID
                //         };



                #endregion



          #region cross join 



                var d = from e in dbcontext.empolyees
                        from dd in dbcontext.Set<Department>()
                        select new
                        {
                            dd.Deptname
                        };

                d = dbcontext.empolyees.SelectMany(dd => dbcontext.Set<Department>()
                .Select(dd => new
                {
                    dd.Deptname
                })) ; 


                foreach (var item in d)
                {
                    Console.WriteLine(item);
                }


                #endregion










                #endregion



            }
        }

    }
}











    
    

