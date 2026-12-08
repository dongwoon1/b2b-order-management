using PortalApi.Repositories;
using PortalApi.Services;

// [추가] JWT 인증에 필요한 using
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// ① 서버를 구성하기 위한 Builder 생성
var builder = WebApplication.CreateBuilder(args);

// ② Controller 사용 등록
builder.Services.AddControllers();

// OpenAPI 문서 생성 기능 등록
builder.Services.AddOpenApi();

// ③ 의존성 주입(DI) 등록
builder.Services.AddScoped<LoginServices>();
builder.Services.AddScoped<LoginRepository>();

// [추가] JWT 인증 설정
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                /** JWT 검증 조건 설정 */
                ValidateIssuer = true,              // 발급자 검증
                ValidateAudience = true,            // 수신자 검증
                ValidateLifetime = true,            // 토큰 만료 검증
                ValidateIssuerSigningKey = true,    // 서명키 검증

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],    // 발급자

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],  // 수신자

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!)),    // 서명키

                ClockSkew = TimeSpan.Zero // 토큰 만료 시간 허용 범위 (기본값 5분)
            };
    });

// [추가] 인가 기능 등록
builder.Services.AddAuthorization();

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

// [추가] JWT 인증
app.UseAuthentication();

// ⑦ 접근 권한 확인
app.UseAuthorization();

// ⑧ Controller의 API 경로 연결
app.MapControllers();

// ⑨ 서버 실행
app.Run();