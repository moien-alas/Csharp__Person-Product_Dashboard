using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Model.DomainModels;
using System;


namespace Model.ServiceModels
{
    public class PersonServiceModel
    {

        #region [- CRUD -]
        //Select ==> ok
        //Insert
        //Update
        //Delete 
        #endregion

        #region [- SelectAll() -]
        public List<Person> SelectAll()
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    var p = context.Person.ToList();
                    return p;
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion

        #region [- Insert() -]
        public void Insert(Person person)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Add(person);
                    context.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion

        #region [- DeleteByIds() -]

        public void Delete(Person person)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Remove(person);
                    context.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }

        public void Update(Person newperson)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    var currentPersonInDatabase = context.Person.Find(newperson.Id);

                    if (currentPersonInDatabase == null)
                    {
                        throw new Exception("شخص موردنظر پیدا نشد.");
                    }

                    System.Diagnostics.Debug.WriteLine($"last person nick name: {currentPersonInDatabase.FirstName}");

                    currentPersonInDatabase.FirstName = newperson.FirstName;
                    currentPersonInDatabase.LastName = newperson.LastName;

                    System.Diagnostics.Debug.WriteLine($"new person nick name: {currentPersonInDatabase.FirstName}");

                    context.SaveChanges();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
    }
    #endregion
}
