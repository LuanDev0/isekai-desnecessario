import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import { Usuario, Perfil } from '../models/models';

const TOKEN_KEY   = 'isekai_jwt';
const USUARIO_KEY = 'isekai_usuario';

type RespostaAuth = { token: string; usuario: Usuario; perfis: Perfil[] };

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);

  private _usuario = signal<Usuario | null>(null);
  readonly usuario = this._usuario.asReadonly();

  constructor() {
    const saved = this.ler(USUARIO_KEY);
    if (saved) this._usuario.set(JSON.parse(saved));
  }

  // "Manter conectado" grava no localStorage; senão no sessionStorage (some ao fechar o navegador).
  private ler(chave: string): string | null {
    return sessionStorage.getItem(chave) ?? localStorage.getItem(chave);
  }

  getToken(): string | null {
    return this.ler(TOKEN_KEY);
  }

  isLogado(): boolean {
    return !!this.getToken();
  }

  private salvarSessao(res: RespostaAuth, manterConectado: boolean) {
    this.limparSessao();
    const storage = manterConectado ? localStorage : sessionStorage;
    storage.setItem(TOKEN_KEY, res.token);
    storage.setItem(USUARIO_KEY, JSON.stringify(res.usuario));
    this._usuario.set(res.usuario);
  }

  private limparSessao() {
    for (const s of [localStorage, sessionStorage]) {
      s.removeItem(TOKEN_KEY);
      s.removeItem(USUARIO_KEY);
    }
  }

  registrar(nomeUsuario: string, senha: string, manterConectado: boolean) {
    return this.http
      .post<RespostaAuth>(`${environment.apiUrl}/auth/registrar`, { nomeUsuario, senha, manterConectado })
      .pipe(tap(res => this.salvarSessao(res, manterConectado)));
  }

  login(nomeUsuario: string, senha: string, manterConectado: boolean) {
    return this.http
      .post<RespostaAuth>(`${environment.apiUrl}/auth/login`, { nomeUsuario, senha, manterConectado })
      .pipe(tap(res => this.salvarSessao(res, manterConectado)));
  }

  logout() {
    this.limparSessao();
    this._usuario.set(null);
  }
}
