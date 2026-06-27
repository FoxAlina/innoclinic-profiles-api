using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.Common.GenericDTOs;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfilesList;

public class GetPatientProfilesListQueryHandler : IRequestHandler<GetPatientProfilesListQuery, BaseResponse<FilteredDataList<PatientProfileDto>>>
{
    protected readonly IPatientProfileRepository _patientProfileRepository;

    public GetPatientProfilesListQueryHandler(
        IPatientProfileRepository patientProfileRepository)
    {
        _patientProfileRepository = patientProfileRepository;
    }

    public async Task<BaseResponse<FilteredDataList<PatientProfileDto>>> Handle(GetPatientProfilesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<FilteredDataList<PatientProfileDto>>();

        try
        {
            var pageNumber = Math.Max(1, request.queryFilter.PageNumber);
            var pageSize = Math.Clamp(request.queryFilter.PageSize, 1, 50);

            IQueryable<PatientProfile> query = await _patientProfileRepository.GetAllFilteredAsync(request.queryFilter, cancellationToken);

            var totalRecords = await query.CountAsync(cancellationToken);

            if (totalRecords == 0)
            {
                throw new DomainException("Patient profiles were not found.");
            }

            List<PatientProfileDto> profileDtoList;

            profileDtoList = await query
                .Select(u => new PatientProfileDto(u.Id,
                    u.ProfileType,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.DateOfBirth,
                    u.Status,
                    u.CreateDateTime))
                .ToListAsync(cancellationToken);

            response.Data = new FilteredDataList<PatientProfileDto>
            {
                Data = profileDtoList,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Patient profiles were found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}