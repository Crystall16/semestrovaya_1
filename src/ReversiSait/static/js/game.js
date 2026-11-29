var boardEl = document.getElementById('board');
var statusEl = document.getElementById('status');
var scoreEl = document.getElementById('score');
var noteEl = document.getElementById('note');
var errorEl = document.getElementById('game-error');
var matchCode = boardEl.dataset.code;

function draw(state) {
    var rows = state.board.length;
    var cols = state.board[0].length;
    boardEl.style.gridTemplateColumns = 'repeat(' + cols + ', 1fr)';
    boardEl.innerHTML = '';

    var legal = state.legal.map(function (m) { return m[0] + ',' + m[1]; });

    for (var r = 0; r < rows; r++) {
        for (var c = 0; c < cols; c++) {
            var cell = document.createElement('div');
            var value = state.board[r][c];
            cell.className = 'cell';
            if (value) cell.className += ' p' + value;
            if (legal.indexOf(r + ',' + c) >= 0) cell.className += ' legal';
            cell.dataset.row = r;
            cell.dataset.col = c;
            cell.addEventListener('click', onCellClick);
            boardEl.appendChild(cell);
        }
    }

    scoreEl.textContent = state.players.map(function (name, i) {
        return state.colors[i] + ' (' + name + '): ' + state.scores[i];
    }).join(' — ');
    noteEl.textContent = state.note || '';

    if (!state.isFinished) {
        var color = state.colors[state.currentPlayer - 1];
        statusEl.textContent = 'Ходит: ' + state.players[state.currentPlayer - 1] + ' (' + color + ')';
    } else if (state.winner === 0) {
        statusEl.textContent = 'Партия окончена. Ничья!';
    } else {
        statusEl.textContent = 'Партия окончена. Победил(а): ' + state.players[state.winner - 1];
    }
}

function onCellClick(event) {
    var cell = event.currentTarget;
    var body = new URLSearchParams({ row: cell.dataset.row, col: cell.dataset.col });

    fetch('/game/' + matchCode + '/move', { method: 'POST', body: body })
        .then(function (response) { return response.json(); })
        .then(function (result) {
            errorEl.textContent = result.error || '';
            errorEl.classList.toggle('hidden', !result.error);
            draw(JSON.parse(result.state));
        })
        .catch(function () {
            errorEl.textContent = 'Ошибка связи с сервером';
            errorEl.classList.remove('hidden');
        });
}

draw(JSON.parse(boardEl.dataset.state));
