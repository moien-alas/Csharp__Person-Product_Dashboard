using Model;
using Model.DomainModels;
using Model.ServiceModels;
using Service.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PersonApplicationService
    {
        private readonly PersonServiceModel _personServiceModel;

        public PersonApplicationService()
        {
            _personServiceModel = new PersonServiceModel();
        }

        #region [- GetAllPerson() -]
        public List<GetPersonDto> GetAllPerson()
        {
            var p = _personServiceModel.SelectAll();
            var getPersonDtos = new List<GetPersonDto>();
            foreach (var item in p)
            {
                var getPersonDto = new GetPersonDto()
                {
                    Id = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                };
                getPersonDtos.Add(getPersonDto);
            }
            return getPersonDtos;
        }
        #endregion

        #region [- Post() -]
        public void Post(PostPersonDto postPersonDto)
        {
            var person = new Person()
            {
                FirstName = postPersonDto.FirstName,
                LastName = postPersonDto.LastName,
            };
            _personServiceModel.Insert(person);
        }
        #endregion

        #region [- Delete() -]
        public void Delete(List<int> personIds)
        {
            if (personIds != null || personIds.Count != 0)
            {
                foreach (var Id in personIds)
                {
                    var person = new Person()
                    {
                        Id = Id
                    };
                    _personServiceModel.Delete(person);
                }
            }
        }

        public void Update(PostUpdatedPersonDto postUpdatedPersonDto)
        {
            var person = new Person()
            {
                Id = postUpdatedPersonDto.Id,
                FirstName = postUpdatedPersonDto.FirstName,
                LastName = postUpdatedPersonDto.LastName,
            };
            _personServiceModel.Update(person);
        }
        #endregion    
    }
}