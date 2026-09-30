const state = {
    token:
        sessionStorage.getItem("token"),
    nome:
        sessionStorage.getItem("nome"),
    email:
        sessionStorage.getItem("email"),
    perfil:
        sessionStorage.getItem("perfil")
};

function apiHeaders() {
    return {
        "Content-Type": "application/json",
        ...(state.token
            ? {
                  Authorization:
                      `Bearer ${state.token}`
              }
            : {})
    };
}

function mostrarMensagem(
    texto
) {
    const elemento =
        document.getElementById(
            "mensagem"
        );

    elemento.textContent = texto;

    elemento.classList.remove(
        "hidden"
    );

    setTimeout(
        () =>
            elemento.classList.add(
                "hidden"
            ),
        3500
    );
}

async function request(
    url,
    options = {}
) {
    const resposta =
        await fetch(
            url,
            {
                ...options,
                headers: {
                    ...apiHeaders(),
                    ...(options.headers || {})
                }
            }
        );

    if (
        resposta.status === 204
    ) {
        return null;
    }

    const texto =
        await resposta.text();

    let corpo = null;

    if (texto) {
        try {
            corpo =
                JSON.parse(texto);
        } catch {
            corpo = texto;
        }
    }

    if (!resposta.ok) {
        const mensagem =
            corpo?.mensagem
            || corpo?.title
            || "Erro na operação.";

        throw new Error(
            mensagem
        );
    }

    return corpo;
}

function salvarSessao(
    dados
) {
    state.token =
        dados.token;

    state.nome =
        dados.nome;

    state.email =
        dados.email;

    state.perfil =
        dados.perfil;

    sessionStorage.setItem(
        "token",
        state.token
    );

    sessionStorage.setItem(
        "nome",
        state.nome
    );

    sessionStorage.setItem(
        "email",
        state.email
    );

    sessionStorage.setItem(
        "perfil",
        state.perfil
    );
}

function limparSessao() {
    state.token = null;
    state.nome = null;
    state.email = null;
    state.perfil = null;

    sessionStorage.clear();
}

function aplicarPerfil() {
    document
        .querySelectorAll(
            ".admin-only"
        )
        .forEach(
            elemento =>
                elemento.classList.toggle(
                    "hidden",
                    state.perfil !== "Admin"
                )
        );

    document
        .querySelectorAll(
            ".cliente-only"
        )
        .forEach(
            elemento =>
                elemento.classList.toggle(
                    "hidden",
                    state.perfil !== "Cliente"
                )
        );
}

async function entrarNoSistema() {
    document
        .getElementById(
            "auth-area"
        )
        .classList
        .add("hidden");

    document
        .getElementById(
            "app-area"
        )
        .classList
        .remove("hidden");

    document
        .getElementById(
            "btn-sair"
        )
        .classList
        .remove("hidden");

    document
        .getElementById(
            "usuario-nome"
        )
        .textContent =
        state.nome;

    document
        .getElementById(
            "usuario-email"
        )
        .textContent =
        state.email;

    document
        .getElementById(
            "usuario-perfil"
        )
        .textContent =
        state.perfil;

    aplicarPerfil();

    await carregarServicos();

    await carregarAgendamentos();

    if (
        state.perfil === "Cliente"
    ) {
        await carregarProfissionais();
    }

    if (
        state.perfil === "Admin"
    ) {
        await carregarDashboard();

        await carregarUsuarios();
    } else {
        montarDashboardBasico();
    }
}

function sair() {
    limparSessao();

    location.reload();
}

function abrirTab(
    nome
) {
    document
        .querySelectorAll(
            ".tab-panel"
        )
        .forEach(
            painel =>
                painel.classList.add(
                    "hidden"
                )
        );

    document
        .querySelectorAll(
            ".tab"
        )
        .forEach(
            botao =>
                botao.classList.remove(
                    "active"
                )
        );

    document
        .getElementById(
            `tab-${nome}`
        )
        ?.classList
        .remove("hidden");

    document
        .querySelector(
            `[data-tab="${nome}"]`
        )
        ?.classList
        .add("active");
}

async function carregarDashboard() {
    const dados =
        await request(
            "/api/dashboard"
        );

    const cards =
        [
            ["Usuários", dados.totalUsuarios],
            ["Profissionais", dados.profissionais],
            ["Clientes", dados.clientes],
            ["Serviços", dados.servicos],
            ["Agendamentos", dados.agendamentos],
            ["Próximos", dados.futuros]
        ];

    montarCards(cards);
}

function montarDashboardBasico() {
    montarCards(
        [
            [
                "Perfil",
                state.perfil
            ],
            [
                "Conta",
                state.nome
            ]
        ]
    );
}

function montarCards(
    cards
) {
    document
        .getElementById(
            "dashboard-cards"
        )
        .innerHTML =
        cards
            .map(
                item =>
                    `
                    <div class="card">
                        <span>${item[0]}</span>
                        <strong>${item[1]}</strong>
                    </div>
                    `
            )
            .join("");
}

async function carregarServicos() {
    const servicos =
        await request(
            "/api/servicos"
        );

    const lista =
        document.getElementById(
            "lista-servicos"
        );

    if (lista) {
        lista.innerHTML =
            servicos.length
                ? servicos
                      .map(
                          servico =>
                              `
                              <div class="list-item">
                                  <h4>${servico.nome}</h4>
                                  <p>${servico.descricao || "Sem descrição"}</p>
                                  <p>
                                      ${servico.duracaoMinutos} min ·
                                      R$ ${Number(servico.preco).toFixed(2)}
                                  </p>
                              </div>
                              `
                      )
                      .join("")
                : "<p>Nenhum serviço cadastrado.</p>";
    }

    const select =
        document.getElementById(
            "agendamento-servico"
        );

    if (select) {
        select.innerHTML =
            '<option value="">Selecione</option>'
            + servicos
                .map(
                    servico =>
                        `
                        <option value="${servico.id}">
                            ${servico.nome}
                        </option>
                        `
                )
                .join("");
    }
}

async function carregarProfissionais() {
    const profissionais =
        await request(
            "/api/profissionais"
        );

    const select =
        document.getElementById(
            "agendamento-profissional"
        );

    select.innerHTML =
        '<option value="">Selecione</option>'
        + profissionais
            .map(
                profissional =>
                    `
                    <option value="${profissional.id}">
                        ${profissional.nome}
                    </option>
                    `
            )
            .join("");
}

async function carregarAgendamentos() {
    const agendamentos =
        await request(
            state.perfil === "Admin"
                ? "/api/agendamentos"
                : "/api/agendamentos/meus"
        );

    const lista =
        document.getElementById(
            "lista-agendamentos"
        );

    lista.innerHTML =
        agendamentos.length
            ? agendamentos
                  .map(
                      item => {
                          const inicio =
                              new Date(
                                  item.inicio
                              )
                              .toLocaleString();

                          const fim =
                              new Date(
                                  item.fim
                              )
                              .toLocaleString();

                          const podeAlterarStatus =
                              state.perfil === "Admin"
                              || state.perfil === "Profissional";

                          const podeCancelar =
                              state.perfil === "Admin"
                              || state.perfil === "Cliente";

                          return `
                              <div class="list-item">
                                  <h4>${item.servicoNome}</h4>
                                  <p>Cliente: ${item.clienteNome}</p>
                                  <p>Profissional: ${item.profissionalNome}</p>
                                  <p>${inicio} até ${fim}</p>
                                  <p>Status: <strong>${item.status}</strong></p>

                                  <div class="actions">
                                      ${
                                          podeAlterarStatus
                                              ? `
                                                <button
                                                    class="btn btn-secondary"
                                                    onclick="alterarStatus('${item.id}', 'Confirmado')"
                                                >
                                                    Confirmar
                                                </button>

                                                <button
                                                    class="btn btn-secondary"
                                                    onclick="alterarStatus('${item.id}', 'Concluido')"
                                                >
                                                    Concluir
                                                </button>
                                              `
                                              : ""
                                      }

                                      ${
                                          podeCancelar
                                              ? `
                                                <button
                                                    class="btn btn-danger"
                                                    onclick="cancelarAgendamento('${item.id}')"
                                                >
                                                    Cancelar
                                                </button>
                                              `
                                              : ""
                                      }
                                  </div>
                              </div>
                          `;
                      }
                  )
                  .join("")
            : "<p>Nenhum agendamento encontrado.</p>";
}

async function alterarStatus(
    id,
    status
) {
    try {
        await request(
            `/api/agendamentos/${id}/status`,
            {
                method: "PATCH",
                body:
                    JSON.stringify(
                        { status }
                    )
            }
        );

        mostrarMensagem(
            "Status atualizado."
        );

        await carregarAgendamentos();
    } catch (erro) {
        mostrarMensagem(
            erro.message
        );
    }
}

async function cancelarAgendamento(
    id
) {
    try {
        await request(
            `/api/agendamentos/${id}/cancelar`,
            {
                method: "PATCH"
            }
        );

        mostrarMensagem(
            "Agendamento cancelado."
        );

        await carregarAgendamentos();
    } catch (erro) {
        mostrarMensagem(
            erro.message
        );
    }
}

async function carregarUsuarios() {
    const usuarios =
        await request(
            "/api/usuarios"
        );

    const lista =
        document.getElementById(
            "lista-usuarios"
        );

    lista.innerHTML =
        usuarios.length
            ? usuarios
                  .map(
                      usuario =>
                          `
                          <div class="list-item">
                              <h4>${usuario.nome}</h4>
                              <p>${usuario.email}</p>
                              <p>
                                  ${usuario.perfil} ·
                                  ${usuario.ativo ? "Ativo" : "Inativo"}
                              </p>

                              <div class="actions">
                                  <button
                                      class="btn btn-secondary"
                                      onclick="alternarUsuario('${usuario.id}')"
                                  >
                                      ${
                                          usuario.ativo
                                              ? "Desativar"
                                              : "Ativar"
                                      }
                                  </button>
                              </div>
                          </div>
                          `
                  )
                  .join("")
            : "<p>Nenhum usuário encontrado.</p>";
}

async function alternarUsuario(
    id
) {
    try {
        await request(
            `/api/usuarios/${id}/ativo`,
            {
                method: "PATCH"
            }
        );

        await carregarUsuarios();

        mostrarMensagem(
            "Usuário atualizado."
        );
    } catch (erro) {
        mostrarMensagem(
            erro.message
        );
    }
}

document
    .getElementById(
        "form-login"
    )
    .addEventListener(
        "submit",
        async event => {
            event.preventDefault();

            try {
                const dados =
                    await request(
                        "/api/auth/login",
                        {
                            method: "POST",
                            body:
                                JSON.stringify(
                                    {
                                        email:
                                            document
                                                .getElementById(
                                                    "login-email"
                                                )
                                                .value,

                                        senha:
                                            document
                                                .getElementById(
                                                    "login-senha"
                                                )
                                                .value
                                    }
                                )
                        }
                    );

                salvarSessao(dados);

                await entrarNoSistema();
            } catch (erro) {
                mostrarMensagem(
                    erro.message
                );
            }
        }
    );

document
    .getElementById(
        "form-register"
    )
    .addEventListener(
        "submit",
        async event => {
            event.preventDefault();

            try {
                const dados =
                    await request(
                        "/api/auth/register",
                        {
                            method: "POST",
                            body:
                                JSON.stringify(
                                    {
                                        nome:
                                            document
                                                .getElementById(
                                                    "register-nome"
                                                )
                                                .value,

                                        email:
                                            document
                                                .getElementById(
                                                    "register-email"
                                                )
                                                .value,

                                        senha:
                                            document
                                                .getElementById(
                                                    "register-senha"
                                                )
                                                .value
                                    }
                                )
                        }
                    );

                salvarSessao(dados);

                await entrarNoSistema();
            } catch (erro) {
                mostrarMensagem(
                    erro.message
                );
            }
        }
    );

document
    .getElementById(
        "form-agendamento"
    )
    .addEventListener(
        "submit",
        async event => {
            event.preventDefault();

            try {
                const valorInicio =
                    document
                        .getElementById(
                            "agendamento-inicio"
                        )
                        .value;

                await request(
                    "/api/agendamentos",
                    {
                        method: "POST",
                        body:
                            JSON.stringify(
                                {
                                    servicoId:
                                        document
                                            .getElementById(
                                                "agendamento-servico"
                                            )
                                            .value,

                                    profissionalId:
                                        document
                                            .getElementById(
                                                "agendamento-profissional"
                                            )
                                            .value,

                                    inicio:
                                        new Date(
                                            valorInicio
                                        )
                                        .toISOString(),

                                    observacoes:
                                        document
                                            .getElementById(
                                                "agendamento-observacoes"
                                            )
                                            .value
                                }
                            )
                    }
                );

                event.target.reset();

                mostrarMensagem(
                    "Agendamento criado."
                );

                await carregarAgendamentos();
            } catch (erro) {
                mostrarMensagem(
                    erro.message
                );
            }
        }
    );

document
    .getElementById(
        "form-servico"
    )
    .addEventListener(
        "submit",
        async event => {
            event.preventDefault();

            try {
                await request(
                    "/api/servicos",
                    {
                        method: "POST",
                        body:
                            JSON.stringify(
                                {
                                    nome:
                                        document
                                            .getElementById(
                                                "servico-nome"
                                            )
                                            .value,

                                    descricao:
                                        document
                                            .getElementById(
                                                "servico-descricao"
                                            )
                                            .value,

                                    duracaoMinutos:
                                        Number(
                                            document
                                                .getElementById(
                                                    "servico-duracao"
                                                )
                                                .value
                                        ),

                                    preco:
                                        Number(
                                            document
                                                .getElementById(
                                                    "servico-preco"
                                                )
                                                .value
                                        )
                                }
                            )
                    }
                );

                event.target.reset();

                await carregarServicos();

                mostrarMensagem(
                    "Serviço cadastrado."
                );
            } catch (erro) {
                mostrarMensagem(
                    erro.message
                );
            }
        }
    );

document
    .getElementById(
        "form-usuario-admin"
    )
    .addEventListener(
        "submit",
        async event => {
            event.preventDefault();

            try {
                await request(
                    "/api/usuarios",
                    {
                        method: "POST",
                        body:
                            JSON.stringify(
                                {
                                    nome:
                                        document
                                            .getElementById(
                                                "usuario-admin-nome"
                                            )
                                            .value,

                                    email:
                                        document
                                            .getElementById(
                                                "usuario-admin-email"
                                            )
                                            .value,

                                    senha:
                                        document
                                            .getElementById(
                                                "usuario-admin-senha"
                                            )
                                            .value,

                                    perfil:
                                        document
                                            .getElementById(
                                                "usuario-admin-perfil"
                                            )
                                            .value
                                }
                            )
                    }
                );

                event.target.reset();

                await carregarUsuarios();

                await carregarDashboard();

                mostrarMensagem(
                    "Usuário criado."
                );
            } catch (erro) {
                mostrarMensagem(
                    erro.message
                );
            }
        }
    );

document
    .querySelectorAll(
        ".tab"
    )
    .forEach(
        botao =>
            botao.addEventListener(
                "click",
                () =>
                    abrirTab(
                        botao.dataset.tab
                    )
            )
    );

document
    .getElementById(
        "btn-atualizar-agendamentos"
    )
    .addEventListener(
        "click",
        carregarAgendamentos
    );

document
    .getElementById(
        "btn-sair"
    )
    .addEventListener(
        "click",
        sair
    );

if (state.token) {
    entrarNoSistema()
        .catch(
            erro => {
                limparSessao();

                mostrarMensagem(
                    erro.message
                );

                setTimeout(
                    () =>
                        location.reload(),
                    1200
                );
            }
        );
}
