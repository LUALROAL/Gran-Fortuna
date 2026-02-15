using GranFortuna.BLL.Contrato;
using GranFortuna.DAL.Contrato;
using GranFortuna.DTO;
using GranFortuna.MODEL;
using GranFortuna.Utility;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.BLL.Servicios
{
  public class UsuarioService : IUsuarioService
  {
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly AppSettings _appSettings;

    public UsuarioService(IUsuarioRepository usuarioRepository, IOptions<AppSettings> appSettings)
    {
      _usuarioRepository = usuarioRepository;
      _appSettings = appSettings.Value;
    }

    public async Task<LoginResponse> Autenticar(LoginRequest login)
    {
      var usuario = await _usuarioRepository.ObtenerPorEmail(login.Email);

      if (usuario == null || !PasswordHasher.VerifyPassword(login.Password, usuario.PasswordHash))
        throw new Exception("Credenciales inválidas");

      if (!usuario.Activo)
        throw new Exception("Usuario desactivado");

      var token = GenerarJWT(usuario);

      return new LoginResponse
      {
        UsuarioId = usuario.UsuarioId,
        Nombre = usuario.Nombre,
        Email = usuario.Email,
        Rol = usuario.Rol,
        Token = token,
        Expiration = DateTime.UtcNow.AddMinutes(_appSettings.ExpirationMinutes)
      };
    }

    public async Task<UsuarioDto> CrearUsuario(UsuarioCreateDto usuarioDto)
    {
      var usuarioExistente = await _usuarioRepository.ObtenerPorEmail(usuarioDto.Email);
      if (usuarioExistente != null)
        throw new Exception("El email ya está registrado");

      var nuevoUsuario = new Usuario
      {
        Nombre = usuarioDto.Nombre,
        Email = usuarioDto.Email,
        PasswordHash = PasswordHasher.HashPassword(usuarioDto.Password),
        Rol = usuarioDto.Rol,
        FechaCreacion = DateTime.Now,
        Activo = true
      };

      var usuarioCreado = await _usuarioRepository.Crear(nuevoUsuario);

      return new UsuarioDto
      {
        UsuarioId = usuarioCreado.UsuarioId,
        Nombre = usuarioCreado.Nombre,
        Email = usuarioCreado.Email,
        Rol = usuarioCreado.Rol,
        FechaCreacion = usuarioCreado.FechaCreacion,
        Activo = usuarioCreado.Activo
      };
    }

    public async Task<List<UsuarioDto>> ObtenerTodos()
    {
      var usuarios = await _usuarioRepository.Consultar(u => u.Activo);
      return usuarios.Select(u => new UsuarioDto
      {
        UsuarioId = u.UsuarioId,
        Nombre = u.Nombre,
        Email = u.Email,
        Rol = u.Rol,
        FechaCreacion = u.FechaCreacion,
        Activo = u.Activo
      }).ToList();
    }

    public async Task<bool> DesactivarUsuario(int id)
    {
      var usuario = await _usuarioRepository.Obtener(id);
      if (usuario == null) return false;

      usuario.Activo = false;
      return await _usuarioRepository.Editar(usuario);
    }

    private string GenerarJWT(Usuario usuario)
    {
      var tokenHandler = new JwtSecurityTokenHandler();
      var key = Encoding.ASCII.GetBytes(_appSettings.Secret);

      var tokenDescriptor = new SecurityTokenDescriptor
      {
        Subject = new ClaimsIdentity(new[]
          {
                    new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.Role, usuario.Rol)
                }),
        Expires = DateTime.UtcNow.AddMinutes(_appSettings.ExpirationMinutes),
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
              SecurityAlgorithms.HmacSha256Signature)
      };

      var token = tokenHandler.CreateToken(tokenDescriptor);
      return tokenHandler.WriteToken(token);
    }
  }
}
