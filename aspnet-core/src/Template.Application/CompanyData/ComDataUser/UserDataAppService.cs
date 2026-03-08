using App.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.Authorization.Users;
using Template.CompanyData.ComDataField;

namespace Template.CompanyData.ComDataUser
{
    public class UserDataAppService : TemplateAppServiceBase, IUserDataAppService
    {
        private readonly IRepository<User, long> _UserRepository;

        public UserDataAppService(IRepository<User, long> userRepository)
        {
            _UserRepository = userRepository;
        }

        public string GetUserNameById(long userId)
        {
            var usr = _UserRepository.Get(userId);
            return usr.FullName;
        }
    }
}
