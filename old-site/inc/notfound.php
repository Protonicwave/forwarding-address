<?php
http_response_code(404);
$title = 'Error';
include '../inc/top.php';
?>
<p><span class="h">Record not found</span></p>
<p>The page you requested could not be located. Please press the Back button on your browser.</p>
<?php
include '../inc/bottom.php';
exit;
