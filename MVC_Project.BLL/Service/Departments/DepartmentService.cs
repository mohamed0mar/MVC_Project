using MVC_Project.BLL.Models.DTO.Department;
using MVC_Project.DAL.Entities.Departments;
using MVC_Project.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.BLL.Service.Departments
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int CreateDepartment(CreateDepartmentDTO department)
        {
            var newDepartment = new Department
            {
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                CreationDate = department.CreationDate,
                CreatedBy = "", // This should be replaced with the actual user
                LastModifiedBy = "" // This should be replaced with the actual user

            };
            _unitOfWork.DepartmentRepository.Add(newDepartment);
            return _unitOfWork.Complete();
        }

        public int DeleteDepartment(int id)
        {
             _unitOfWork.DepartmentRepository.Delete(id);
            return _unitOfWork.Complete();
        }

        public DepartmentDetailsDTO? GetDepartmentById(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);
            if (department == null)
                return null;
            return new DepartmentDetailsDTO(
                department.Id,
                department.Name,
                department.Code,
                department.Description,
                department.CreationDate,
                department.CreatedBy,
                department.CreatedOn,
                department.LastModifiedBy,
                department.LastModifiedOn
                );

        }

        public IEnumerable<DepartmentDTO> GetDepartments()
        {
            var departments = _unitOfWork.DepartmentRepository.GetAll();
            
            foreach (var department in departments)
            {
                yield return new DepartmentDTO(
                    department.Id,
                    department.Name,
                    department.Code,
                    department.CreationDate
                    );
            }

        }

        public int UpdateDepartment(UpdateDepartmentDTO department)
        {
            var updateDepartment = new Department()
            {
                Id = department.ID,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                CreationDate = department.CreationDate,
                CreatedBy = "", // This should be replaced with the actual user
                LastModifiedBy = "" // This should be replaced with the actual user

            };
            _unitOfWork.DepartmentRepository.Update(updateDepartment);
            return _unitOfWork.Complete();
        }
    }
}
