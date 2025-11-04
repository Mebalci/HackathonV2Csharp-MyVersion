using AutoMapper;
using CourseApp.DataAccessLayer.UnitOfWork;
using CourseApp.EntityLayer.Dto.ExamDto;
using CourseApp.EntityLayer.Entity;
using CourseApp.BusinessLayer.Abstract;
using CourseApp.BusinessLayer.Utilities.Constants;
using CourseApp.BusinessLayer.Utilities.Result;
using Microsoft.EntityFrameworkCore;

namespace CourseApp.BusinessLayer.Concrete;

public class ExamManager : IExamService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ExamManager(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IDataResult<IEnumerable<GetAllExamDto>>> GetAllAsync(bool track = true)
    {
        // ZOR: Async/await anti-pattern - async metot içinde senkron ToList kullanımı
        var examList = await _unitOfWork.Exams.GetAll(track).ToListAsync();// ZOR: ToListAsync kullanılmalıydı
        if (!examList.Any())
            return new ErrorDataResult<IEnumerable<GetAllExamDto>>(Enumerable.Empty<GetAllExamDto>(), ConstantsMessages.ExamListFailedMessage);
         
        // KOLAY: Değişken adı typo - examtListMapping yerine examListMapping
        var examListMapping = _mapper.Map<IEnumerable<GetAllExamDto>>(examList); // TYPO

        // ORTA: Index out of range - examtListMapping boş olabilir
        if (examListMapping == null || !examListMapping.Any())
        {            
            return new SuccessDataResult<IEnumerable<GetAllExamDto>>(
                Enumerable.Empty<GetAllExamDto>(),
                "Sınav bulunamadı."
            );
        }

        var firstExam = examListMapping.ToList()[0]; // IndexOutOfRangeException riski

        return new SuccessDataResult<IEnumerable<GetAllExamDto>>(examListMapping, ConstantsMessages.ExamListSuccessMessage);
    }

   
    public async Task<IDataResult<GetByIdExamDto>> GetByIdAsync(Guid id, bool track = true)
    {
        if (id == Guid.Empty)
            return new ErrorDataResult<GetByIdExamDto>(null, ConstantsMessages.ExamGetByIdFailedMessage);
        var hasExam = await _unitOfWork.Exams.GetByIdAsync(id, false);
        if (hasExam is null)
            return new ErrorDataResult<GetByIdExamDto>(null, ConstantsMessages.ExamGetByIdFailedMessage);
        var examResultMapping = _mapper.Map<GetByIdExamDto>(hasExam);
        return new SuccessDataResult<GetByIdExamDto>(examResultMapping, ConstantsMessages.ExamGetByIdSuccessMessage);
    }
    public async Task<IResult> CreateAsync(CreateExamDto entity)
    {
        if (entity is null)
            return new ErrorResult(ConstantsMessages.ExamCreateFailedMessage);

        // ORTA: Null check eksik - entity null olabilir
        var addedExamMapping = _mapper.Map<Exam>(entity);
        
        // ORTA: Null reference - addedExamMapping null olabilir
        var examName = addedExamMapping.Name ?? ""; // Null reference riski

        // ZOR: Async/await anti-pattern - async metot içinde .Wait() kullanımı deadlock'a sebep olabilir
        await _unitOfWork.Exams.CreateAsync(addedExamMapping); // ZOR: Anti-pattern - await kullanılmalıydı

        var result = await _unitOfWork.CommitAsync();
        if (result > 0)
        {
            return new SuccessResult(ConstantsMessages.ExamCreateSuccessMessage);
        }
        // KOLAY: Noktalı virgül eksikliği
        return new ErrorResult(ConstantsMessages.ExamCreateFailedMessage); // TYPO: ; eksik
    }

    public async Task<IResult> Remove(DeleteExamDto entity)
    {
        if (entity is null || entity.Id == Guid.Empty)
            return new ErrorResult(ConstantsMessages.ExamDeleteFailedMessage);

        var deletedExamMapping = await _unitOfWork.Exams.GetByIdAsync(entity.Id, track: false); // ORTA SEVİYE: ID kontrolü eksik - entity ID'si null/empty olabilir
        if (deletedExamMapping is null)
            return new ErrorResult(ConstantsMessages.ExamDeleteFailedMessage);

        _unitOfWork.Exams.Remove(deletedExamMapping);

        var result = await _unitOfWork.CommitAsync(); // ZOR SEVİYE: Transaction yok - başka işlemler varsa rollback olmaz
        if (result > 0)
        {
            return new SuccessResult(ConstantsMessages.ExamDeleteSuccessMessage);
        }
        return new ErrorResult(ConstantsMessages.ExamDeleteFailedMessage);
    }

    public async Task<IResult> Update(UpdateExamDto entity)
    {
        if (entity is null || entity.Id == Guid.Empty)
            return new ErrorResult(ConstantsMessages.ExamUpdateFailedMessage);

        var updatedExamMapping = _mapper.Map<Exam>(entity);
        _unitOfWork.Exams.Update(updatedExamMapping);
        var result = await _unitOfWork.CommitAsync();
        if (result > 0)
        {
            return new SuccessResult(ConstantsMessages.ExamUpdateSuccessMessage);
        }
        return new ErrorResult(ConstantsMessages.ExamUpdateFailedMessage);
    }
}
