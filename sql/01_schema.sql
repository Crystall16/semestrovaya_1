CREATE TABLE IF NOT EXISTS users (
    id            SERIAL PRIMARY KEY,
    login         VARCHAR(20)  NOT NULL UNIQUE,
    password_hash VARCHAR(64)  NOT NULL,
    role          VARCHAR(10)  NOT NULL DEFAULT 'user',
    created_at    TIMESTAMP    NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS doc_sections (
    id         SERIAL PRIMARY KEY,
    title      VARCHAR(200) NOT NULL,
    content    TEXT         NOT NULL,
    sort_order INT          NOT NULL DEFAULT 0,
    updated_at TIMESTAMP    NOT NULL DEFAULT now(),
    author_id  INT REFERENCES users(id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS matches (
    id           SERIAL PRIMARY KEY,
    code         VARCHAR(32) NOT NULL UNIQUE,
    player1_name VARCHAR(20) NOT NULL,
    player2_name VARCHAR(20) NOT NULL,
    player3_name VARCHAR(20),
    player4_name VARCHAR(20),
    game         VARCHAR(20) NOT NULL DEFAULT 'Reversi',
    state_json   TEXT        NOT NULL,
    status       VARCHAR(10) NOT NULL DEFAULT 'active',
    winner       VARCHAR(20),
    created_at   TIMESTAMP   NOT NULL DEFAULT now(),
    user_id      INT REFERENCES users(id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS comments (
    id          SERIAL PRIMARY KEY,
    section_id  INT          NOT NULL REFERENCES doc_sections(id) ON DELETE CASCADE,
    user_id     INT REFERENCES users(id) ON DELETE SET NULL,
    author_name VARCHAR(20)  NOT NULL,
    text        VARCHAR(500) NOT NULL,
    rating      INT          NOT NULL CHECK (rating BETWEEN 1 AND 5),
    created_at  TIMESTAMP    NOT NULL DEFAULT now()
);
