using PortalApi.Repositories;
using PortalApi.Services;

// ① 서버를 구성하기 위한 Builder 생성
var builder = WebApplication.CreateBuilder(args);

// ② Controller 사용 등록
builder.Services.AddControllers();

// OpenAPI 문서 생성 기능 등록
builder.Services.AddOpenApi();

// ③ 의존성 주입(DI) 등록
builder.Services.AddScoped<LoginServices>();
builder.Services.AddScoped<LoginRepository>();

// ④ CORS 정책 등록
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Angular",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// ⑤ 등록한 설정을 기반으로 애플리케이션 생성
var app = builder.Build();

// ⑥ CORS 정책 적용
app.UseCors("Angular");

// 개발 환경에서만 OpenAPI 제공
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTP 요청을 HTTPS로 전환
app.UseHttpsRedirection();

// ⑦ 접근 권한 확인
app.UseAuthorization();

// ⑧ Controller의 API 경로 연결
app.MapControllers();

// ⑨ 서버 실행
app.Run();
