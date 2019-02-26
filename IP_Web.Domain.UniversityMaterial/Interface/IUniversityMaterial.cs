using IP_Web.DataAccess.IP;
using IP_Web.Domain.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.UniversityMaterial.Interface
{
	internal class IUniversityMaterial : IRepository<SBRD_UNIVERSITY_MTL>
	{
		public void Add(SBRD_UNIVERSITY_MTL entity)
		{
			throw new NotImplementedException();
		}

		public IEnumerable<SBRD_UNIVERSITY_MTL> All(bool @readonly = false)
		{
			throw new NotImplementedException();
		}

		public void Delete(SBRD_UNIVERSITY_MTL entity)
		{
			throw new NotImplementedException();
		}

		public IEnumerable<SBRD_UNIVERSITY_MTL> Find(Expression<Func<SBRD_UNIVERSITY_MTL, bool>> predicate, bool @readonly = false)
		{
			throw new NotImplementedException();
		}

		public SBRD_UNIVERSITY_MTL Get(int id)
		{
			throw new NotImplementedException();
		}

		public void Update(SBRD_UNIVERSITY_MTL entity)
		{
			throw new NotImplementedException();
		}
	}
}