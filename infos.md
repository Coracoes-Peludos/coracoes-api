Perfeito! Com Angular 17 no frontend e .NET no backend, você tem um ótimo stack. Agora que você já tem o backend bem encaminhado, vamos integrar o **login com Google e login/cadastro manual** no Angular. Te explico os dois fluxos e como conectar com seu backend:

---

## ✅ Fluxos de Autenticação no Angular

### 1. Cadastro/Login Manual

Formulário comum com email/senha → envia pro backend → backend retorna token JWT → salva no localStorage

### 2. Login com Google

Usa biblioteca do Google para login → pega o `id_token` do Google → envia pro backend → backend verifica e gera JWT → salva no localStorage

---

## 🧰 1. Instalar Bibliotecas no Angular

### Google Identity Services SDK (nova versão oficial):

```bash
npm install @types/gapi @types/gapi.auth2
```

Adicione o script do Google no `index.html`:

```html
<script src="https://accounts.google.com/gsi/client" async defer></script>
```

---

## 🛠️ 2. AuthService (Angular)

Crie um serviço `auth.service.ts`:

```ts
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = 'https://localhost:5001/api/auth';

  constructor(private http: HttpClient) {}

  register(data: { name: string; email: string; password: string }) {
    return this.http.post(`${this.apiUrl}/register`, data);
  }

  login(data: { email: string; password: string }) {
    return this.http.post<{ token: string }>(`${this.apiUrl}/login`, data);
  }

  loginWithGoogle(idToken: string) {
    return this.http.post<{ token: string }>(`${this.apiUrl}/google-login`, { idToken });
  }

  saveToken(token: string) {
    localStorage.setItem('token', token);
  }

  getToken() {
    return localStorage.getItem('token');
  }

  logout() {
    localStorage.removeItem('token');
  }
}
```

---

## 🧪 3. Componente de Login

```ts
import { Component, AfterViewInit } from '@angular/core';
import { AuthService } from '../services/auth.service';

declare const google: any;

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
})
export class LoginComponent implements AfterViewInit {
  constructor(private authService: AuthService) {}

  ngAfterViewInit(): void {
    google.accounts.id.initialize({
      client_id: 'SUA_GOOGLE_CLIENT_ID',
      callback: (response: any) => this.handleCredentialResponse(response),
    });

    google.accounts.id.renderButton(
      document.getElementById('googleBtn'),
      { theme: 'outline', size: 'large' }
    );
  }

  handleCredentialResponse(response: any) {
    const idToken = response.credential;

    this.authService.loginWithGoogle(idToken).subscribe({
      next: (res) => {
        this.authService.saveToken(res.token);
        console.log('Login com Google feito!');
      },
      error: (err) => console.error('Erro no login com Google', err)
    });
  }
}
```

### HTML (`login.component.html`):

```html
<form (submit)="onLogin(email.value, password.value)">
  <input type="email" #email placeholder="Email" required />
  <input type="password" #password placeholder="Senha" required />
  <button type="submit">Entrar</button>
</form>

<div id="googleBtn"></div>
```

---

## 🌐 4. Endpoint no Backend para Google Login

Crie no seu controller `.NET`:

```csharp
[HttpPost("google-login")]
public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto dto)
{
    var client = new HttpClient();
    var googleResponse = await client.GetStringAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={dto.IdToken}");

    var payload = JsonSerializer.Deserialize<GooglePayload>(googleResponse);

    if (payload == null || string.IsNullOrEmpty(payload.Email))
        return Unauthorized("Token inválido.");

    var user = _context.Users.FirstOrDefault(u => u.Email == payload.Email);

    if (user == null)
    {
        user = new UserClass
        {
            Email = payload.Email,
            Name = payload.Name,
            Password = Guid.NewGuid().ToString() // dummy password
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    var token = GenerateJwtToken(user);
    return Ok(new { Token = token });
}
```

### DTOs:

```csharp
public class GoogleLoginDto
{
    public string IdToken { get; set; } = default!;
}

public class GooglePayload
{
    public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Picture { get; set; } = default!;
}
```

---

## 🔐 5. Protegendo Rotas no Angular

Crie um **AuthGuard**:

```bash
ng generate guard auth
```

```ts
import { Injectable } from '@angular/core';
import {
  CanActivate,
  Router
} from '@angular/router';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private auth: AuthService, private router: Router) {}

  canActivate(): boolean {
    const token = this.auth.getToken();
    if (!token) {
      this.router.navigate(['/login']);
      return false;
    }
    return true;
  }
}
```

Use no `app-routing.module.ts`:

```ts
{ path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard] },
```

---

## 🧾 Conclusão

Você agora tem:

* [x] Cadastro e login via email/senha
* [x] Login com Google usando `id_token`
* [x] JWT gerado pelo backend
* [x] Guardas de rota no Angular

---

Se quiser, posso te gerar um exemplo funcional mínimo de repositório Angular + .NET com tudo isso pronto. Deseja isso?
