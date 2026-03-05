using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ActividadDPWA.Data;
using ActividadDPWA.Models;
using ActividadDPWA.Services;

namespace ActividadDPWA.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .ToListAsync();
            return View(usuarios);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.UsuarioId == id);
            
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UsuarioId,Email,Password,Rol,Nombre,Telefono,Direccion")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Email == usuario.Email);
                
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Este email ya está registrado");
                    return View(usuario);
                }

                usuario.Password = PasswordHasher.HashPassword(usuario.Password);

                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            return View(usuario);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            
            var viewModel = new UsuarioEditViewModel
            {
                UsuarioId = usuario.UsuarioId,
                Email = usuario.Email,
                Rol = usuario.Rol,
                Nombre = usuario.Nombre,
                Telefono = usuario.Telefono,
                Direccion = usuario.Direccion
            };
            
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UsuarioEditViewModel viewModel)
        {
            if (id != viewModel.UsuarioId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _context.Usuarios
                        .FirstOrDefaultAsync(u => u.Email == viewModel.Email && u.UsuarioId != id);
                    
                    if (existingUser != null)
                    {
                        ModelState.AddModelError("Email", "Este email ya está registrado");
                        return View(viewModel);
                    }

                    var usuarioOriginal = await _context.Usuarios.FindAsync(id);
                    if (usuarioOriginal == null)
                    {
                        return NotFound();
                    }

                    usuarioOriginal.Email = viewModel.Email;
                    usuarioOriginal.Rol = viewModel.Rol;
                    usuarioOriginal.Nombre = viewModel.Nombre;
                    usuarioOriginal.Telefono = viewModel.Telefono;
                    usuarioOriginal.Direccion = viewModel.Direccion;
                    
                    if (!string.IsNullOrWhiteSpace(viewModel.Password))
                    {
                        usuarioOriginal.Password = PasswordHasher.HashPassword(viewModel.Password);
                    }

                    _context.Update(usuarioOriginal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(viewModel.UsuarioId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.UsuarioId == id);
            
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.UsuarioId == id);
        }
    }
}
