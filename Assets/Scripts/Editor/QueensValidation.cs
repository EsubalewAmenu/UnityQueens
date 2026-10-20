using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Queens.Editor
{
    public static class QueensValidation
    {
        public static void VerifyAndRender(){Run();QueensGroupedHintTests.Run();QueensFeatureTests.Run();QueensAdTests.Run();QueensPreview.Render();}
        // Normalize labels and all eight square symmetries to detect recycled layouts.
        private static string LayoutKey(QueensLevel level)
        {
            var keys=new List<string>();int n=level.size;
            for(int flip=0;flip<2;flip++)for(int turn=0;turn<4;turn++)
            {
                var map=new int[n*n];
                for(int cell=0;cell<map.Length;cell++)
                {
                    int r=cell/n,c=cell%n;if(flip==1)c=n-1-c;
                    for(int t=0;t<turn;t++){int next=c;c=n-1-r;r=next;}
                    map[r*n+c]=level.regions[cell];
                }
                var labels=new Dictionary<int,int>();
                keys.Add(string.Join(",",map.Select(v=>{if(!labels.ContainsKey(v))labels[v]=labels.Count;return labels[v];})));
            }
            return n+":"+keys.OrderBy(k=>k,StringComparer.Ordinal).First();
        }
        private static int ExpectedSize(int id)
        {
            if(id>=471)return id==475||id>=481&&id<=483||id==485||id==490||id==495?8:9;
            if(id>=431)return id==435||id>=441&&id<=443||id==445||id==450||id==455||id>=461&&id<=463||id==465||id==470?8:9;
            if(id>=391)return id==401||id==402||id==403||id==405||id==410||id==415?7:id==424||id>=426&&id<=429?9:8;
            if(id>=311)return id==315||id>=321&&id<=323||id==325||id==330||id==335?7:8;
            if(id==304||id>=306&&id<=309)return 8;
            if(id>=191)return id==195||id>=201&&id<=203||id==205||id==210||id==215?6:7;
            if(id==184||id>=186&&id<=189)return 7;
            if(id>=111&&id!=115||id==84||id>=86&&id<=89||id>=91&&id<=94||id>=96&&id<=100||id==104||id>=106&&id<=109)return 6;
            return id==8||id==24||id>=26&&id<=29||id>=31&&id!=35?5:4;
        }
        [MenuItem("Tools/Queens/Validate Campaign")]
        public static void Run()
        {
            int assertions=0;
            Action<bool,string> check=(ok,message)=>{assertions++;if(!ok)throw new Exception(message);};
            var levels=QueensCampaign.Levels;check(levels.Length==500,"The full five hundred-level campaign ships.");
            var layouts = new HashSet<string>();
            foreach(var level in levels)
            {
                level.Validate();check(level.CountSolutions(100)==1,"Unique full board: "+level.id);
                check(level.tutorial==(level.id<=2),"Only the first two levels are marked as tutorials.");
                string layout=LayoutKey(level);
                if(level.id>=11)
                {
                    check(!layouts.Contains(layout),"New level is not a rotated/reflected prior partition: "+level.id);
                    check(level.size==ExpectedSize(level.id),"Board size follows the design brief: "+level.id);
                }
                layouts.Add(layout);
                check(level.givens.Length==(level.id==1?2:level.id==2?1:0),"Only tutorials have fixed queens.");
                check((level.lesson!=null)==(level.id<=2),"Only Levels 1 and 2 are tutorials.");
                var puzzle=new QueensPuzzle(level);check(!puzzle.Solved,"Initial board does not win.");
                int target;string prompt=puzzle.Guidance(out target);
                check(level.id<=2||target==-1,"No automatic square hint on normal levels.");
                foreach(int given in level.givens){puzzle.Cycle(given);check(puzzle.Cells[given]==2&&!puzzle.CanUndo,"Fixed queen immutable.");}
                int cell=Enumerable.Range(0,puzzle.Cells.Length).First(c=>!puzzle.IsGiven(c));
                puzzle.Cycle(cell);check(puzzle.Cells[cell]==1,"First tap is X.");
                puzzle.Cycle(cell);check(puzzle.Cells[cell]==2,"Second tap is queen.");
                puzzle.Undo();check(puzzle.Cells[cell]==1,"Undo works.");
                puzzle.Clear();check(puzzle.QueenCount==level.givens.Length,"Clear keeps only tutorial givens.");
                puzzle.Undo();check(puzzle.Cells[cell]==1,"Clear is undoable.");
                var stale=puzzle.Capture();stale.revision--;check(!puzzle.Restore(stale),"Old tutorial saves rejected.");
                check(!puzzle.Restore(new[]{99}),"Malformed board rejected.");
                puzzle=new QueensPuzzle(level);var steps=new List<string>();var regionSingles=new List<int>();
                for(int step=0;step<level.size*level.size*3&&!puzzle.Solved;step++)
                {
                    var before=puzzle.Capture();string hint=puzzle.Hint(out target);
                    check(puzzle.Cells.SequenceEqual(before.cells),"Hint never changes the board.");check(target>=0,"No-guess progress: "+level.id+" "+hint);steps.Add(hint);
                    if(hint.StartsWith("Only "))
                    {
                        check(level.solution.Contains(target),"Queen hint is sound: "+level.id);
                        if(hint.Contains("in region "))regionSingles.Add(target);
                        puzzle.Cycle(target);puzzle.Cycle(target);
                    }
                    else
                    {
                        check(hint.StartsWith("Every possible queen")||hint.StartsWith("Regions ")||hint.StartsWith("Rows ")||hint.StartsWith("Columns "),"Unexpected deduction.");
                        check(!level.solution.Contains(target),"Elimination hint preserves the unique solution: "+level.id);
                        if(hint.StartsWith("Rows ")||hint.StartsWith("Columns "))
                        {
                            var match=Regex.Match(hint,@"^(Rows|Columns) (\d+) and (\d+) each have candidates only in (columns|rows) (\d+) and (\d+)\.");
                            check(match.Success,"Line-pair hint names both source lines and both reserved lines.");
                            bool row=match.Groups[1].Value=="Rows";int first=int.Parse(match.Groups[2].Value)-1,second=int.Parse(match.Groups[3].Value)-1;
                            int line1=int.Parse(match.Groups[5].Value)-1,line2=int.Parse(match.Groups[6].Value)-1;
                            var queens=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]==2).ToArray();
                            var options=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]!=1&&!queens.Any(q=>level.Conflicts(q,c))).ToArray();
                            check(first<second&&line1<line2&&match.Groups[4].Value==(row?"columns":"rows"),"Line pair uses distinct, perpendicular lines.");
                            foreach(int source in new[]{first,second})
                            {
                                var live=options.Where(c=>(row?c/level.size:c%level.size)==source).ToArray();
                                check(!queens.Any(q=>(row?q/level.size:q%level.size)==source)&&live.Length==2&&live.Select(c=>row?c%level.size:c/level.size).OrderBy(v=>v).SequenceEqual(new[]{line1,line2}),"Each unfilled source line has exactly the two reserved destinations.");
                            }
                            check(options.Contains(target)&&!new[]{first,second}.Contains(row?target/level.size:target%level.size)&&new[]{line1,line2}.Contains(row?target%level.size:target/level.size),"Line pair removes only an outside source line from its reserved destinations.");
                            var answer=level.solution;
                            try{level.solution=new int[0];int actual;check(puzzle.Hint(out actual)==hint&&actual==target,"Line-pair hint does not consult the answer.");}
                            finally{level.solution=answer;}
                            // Releasing earlier queens and one note exposes a third destination.
                            var nearState=puzzle.Capture();for(int i=0;i<nearState.cells.Length;i++)if(nearState.cells[i]==2)nearState.cells[i]=0;
                            int extra=Enumerable.Range(0,puzzle.Cells.Length).First(c=>(row?c/level.size:c%level.size)==first&&!new[]{line1,line2}.Contains(row?c%level.size:c/level.size));nearState.cells[extra]=0;
                            var nearMiss=new QueensPuzzle(level);check(nearMiss.Restore(nearState),"Line-pair near-miss state restores.");
                            int ignored;check(!nearMiss.Hint(out ignored).StartsWith(match.Value),"Three live destinations prevent the same line-pair deduction.");
                        }
                        if(hint.StartsWith("Regions ")&&hint.Contains("Their three queens"))
                        {
                            var match=Regex.Match(hint,@"^Regions ([A-L]), ([A-L]) and ([A-L]) have candidates only in (rows|columns) (\d+), (\d+) and (\d+)\.");
                            check(match.Success,"Triple hint names three colors and three reserved lines.");
                            var colors=new[]{match.Groups[1].Value[0]-'A',match.Groups[2].Value[0]-'A',match.Groups[3].Value[0]-'A'};
                            bool row=match.Groups[4].Value=="rows";
                            var lines=new[]{int.Parse(match.Groups[5].Value)-1,int.Parse(match.Groups[6].Value)-1,int.Parse(match.Groups[7].Value)-1};
                            var queens=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]==2).ToArray();
                            var options=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]!=1&&!queens.Any(q=>level.Conflicts(q,c))).ToArray();
                            check(colors.Distinct().Count()==3&&lines.Distinct().Count()==3&&!queens.Any(q=>colors.Contains(level.regions[q])),"Triple uses three unfinished colors and three distinct lines.");
                            foreach(int color in colors)
                            {
                                var live=options.Where(c=>level.regions[c]==color).ToArray();
                                check(live.Length>=2&&live.All(c=>lines.Contains(row?c/level.size:c%level.size)),"Each triple color has multiple candidates inside its reserved lines.");
                            }
                            check(options.Where(c=>colors.Contains(level.regions[c])).Select(c=>row?c/level.size:c%level.size).Distinct().OrderBy(v=>v).SequenceEqual(lines),"The union of live candidate lines is exactly three.");
                            check(options.Contains(target)&&!colors.Contains(level.regions[target])&&lines.Contains(row?target/level.size:target%level.size),"Triple excludes only another color from the reserved lines.");
                            var answer=level.solution;
                            try{level.solution=new int[0];int actual;check(puzzle.Hint(out actual)==hint&&actual==target,"Triple hint does not consult the answer.");}
                            finally{level.solution=answer;}
                            // A live candidate on a fourth line breaks this reservation.
                            var nearState=puzzle.Capture();
                            for(int i=0;i<nearState.cells.Length;i++)if(nearState.cells[i]==2)nearState.cells[i]=0;
                            int extra=Enumerable.Range(0,puzzle.Cells.Length).First(c=>!lines.Contains(row?c/level.size:c%level.size));
                            nearState.cells[extra]=0;
                            var changed=JsonUtility.FromJson<QueensLevel>(JsonUtility.ToJson(level));changed.regions[extra]=colors[0];
                            var nearMiss=new QueensPuzzle(changed);check(nearMiss.Restore(nearState),"Near-triple probe restores the player marks.");
                            int ignored;check(!nearMiss.Hint(out ignored).StartsWith(match.Value),"A fourth live line prevents the same triple deduction.");
                        }
                        else if(hint.StartsWith("Regions "))
                        {
                            var match=Regex.Match(hint,@"^Regions ([A-L]) and ([A-L]) each have candidates only in (rows|columns) (\d+) and (\d+)\.");
                            check(match.Success,"Pair hint names both colors and both lines.");
                            int first=match.Groups[1].Value[0]-'A',second=match.Groups[2].Value[0]-'A';
                            bool row=match.Groups[3].Value=="rows";int line1=int.Parse(match.Groups[4].Value)-1,line2=int.Parse(match.Groups[5].Value)-1;
                            var queens=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]==2).ToArray();
                            var options=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]!=1&&!queens.Any(q=>level.Conflicts(q,c))).ToArray();
                            check(first!=second&&line1<line2&&!queens.Any(q=>level.regions[q]==first||level.regions[q]==second),"Pair uses two unfinished colors and distinct lines.");
                            foreach(int color in new[]{first,second})
                            {
                                var live=options.Where(c=>level.regions[c]==color).ToArray();
                                check(live.Length>=2&&live.Select(c=>row?c/level.size:c%level.size).Distinct().OrderBy(v=>v).SequenceEqual(new[]{line1,line2}),"Each color still has candidates in both reserved lines.");
                            }
                            check(options.Contains(target)&&level.regions[target]!=first&&level.regions[target]!=second&&new[]{line1,line2}.Contains(row?target/level.size:target%level.size),"Pair removes only another color from its two lines.");
                            var answer=level.solution;
                            try{level.solution=new int[0];int actual;check(puzzle.Hint(out actual)==hint&&actual==target,"Pair hint does not consult the answer.");}
                            finally{level.solution=answer;}
                            // An additional live candidate on a third line invalidates this pair.
                            int extra=options.Where(c=>!new[]{line1,line2}.Contains(row?c/level.size:c%level.size)).DefaultIfEmpty(-1).First();
                            if(extra>=0)
                            {
                                var changed=JsonUtility.FromJson<QueensLevel>(JsonUtility.ToJson(level));changed.regions[extra]=first;
                                var nearMiss=new QueensPuzzle(changed);check(nearMiss.Restore(before),"Near-pair probe restores the same player marks.");
                                int ignored;string next=nearMiss.Hint(out ignored);
                                check(!next.StartsWith(match.Value),"A third live line prevents the same pair deduction.");
                            }
                        }
                        if(hint.Contains("This row belongs")||hint.Contains("This column belongs"))
                        {
                            int color=hint[hint.IndexOf("region ",StringComparison.Ordinal)+7]-'A';
                            var queens=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]==2).ToArray();
                            var options=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>level.regions[c]==color&&puzzle.Cells[c]!=1&&!queens.Any(q=>level.Conflicts(q,c))).ToArray();
                            bool row=hint.Contains("This row belongs");
                            check(options.Length>=2&&options.All(c=>(row?c/level.size:c%level.size)==(row?options[0]/level.size:options[0]%level.size)),"Reservation keeps multiple candidates on one line.");
                            check(level.regions[target]!=color&&(row?target/level.size:target%level.size)==(row?options[0]/level.size:options[0]%level.size),"Reservation removes a different color on that line.");
                        }
                        if(hint.Contains(" touches ")||hint.Contains(" conflicts ")||hint.Contains("This color belongs"))
                        {
                            string source=hint.Substring("Every possible queen in ".Length);
                            int type=source.StartsWith("row ")?0:source.StartsWith("column ")?1:2;
                            int key=type==2?source[7]-'A':int.Parse(source.Substring(type==0?4:7).Split(' ')[0])-1;
                            var queens=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>puzzle.Cells[c]==2).ToArray();
                            var options=Enumerable.Range(0,puzzle.Cells.Length).Where(c=>(type==0?c/level.size==key:type==1?c%level.size==key:level.regions[c]==key)&&puzzle.Cells[c]!=1&&!queens.Any(q=>level.Conflicts(q,c))).ToArray();
                            check(options.Length>=2,"All-candidate deductions retain multiple possible queens.");
                            check(options.All(c=>level.Conflicts(c,target)),"Every candidate really conflicts with the excluded square.");
                            if(hint.Contains(" touches "))check(options.All(c=>Math.Abs(c/level.size-target/level.size)<=1&&Math.Abs(c%level.size-target%level.size)<=1),"Shared-neighbor explanation is exact.");
                            else if(hint.Contains("This color belongs"))
                            {
                                check(type<2&&options.All(c=>level.regions[c]==level.regions[target]),"Line-to-color lock has a single candidate color.");
                                check(type==0?target/level.size!=key:target%level.size!=key,"Line-to-color lock eliminates the color outside its reserved line.");
                            }
                        }
                        puzzle.Cycle(target);
                    }
                }
                check(puzzle.Solved,"Rule hints solve level "+level.id);
                if(level.id>=41&&level.id<=60)check(steps.Any(h=>h.Contains("This row belongs")),"Row chapter uses an explained reservation: "+level.id);
                if(level.id>=61&&level.id<=80)check(steps.Any(h=>h.Contains("This column belongs")),"Column chapter uses an explained reservation: "+level.id);
                if(level.id>=81&&level.id<=100&&level.id!=91&&level.id!=94)check(steps.Any(h=>h.Contains(" touches ")),"Personal Space chapter uses a shared-neighbor deduction: "+level.id);
                if(level.id==91)check(steps.Any(h=>h.Contains("same row")&&h.Contains("same column")),"Distant partners use mixed row/column exclusion.");
                if(level.id==94)check(steps.Any(h=>h.Contains("same color")&&h.Contains("touching")),"Mixed reasons include color and touching.");
                if(level.id>=101&&level.id<=120)check(steps.Any(h=>h.Contains("This color belongs")),"Color chapter uses line-to-color reservation: "+level.id);
                if(level.id==75||level.id==85||level.id==95||level.id==105)check(steps.Count==level.size+1,"New recovery puzzles have one exclusion and a singles finish.");
                if(level.id==35)check(steps.Count==4,"Small recovery is a direct singles chain.");
                if(level.id==45||level.id==55||level.id==65)check(steps.Count==level.size+1,"Recovery has one reservation then singles.");
                if(level.id>=121&&level.id<=140)check(regionSingles.Any(c=>level.regions.Count(v=>v==level.regions[c])>=3),"Region chapter completes a nontrivial color: "+level.id);
                if(level.id==115)check(steps.Count==level.size+1,"Level 115 has one color reservation then singles.");
                if(level.id==125)check(steps.Count==level.size+2,"Level 125 has two exclusions then a singles finish.");
                if(level.id==135||level.id==145)check(steps.Count<=level.size+2,"Recovery levels keep short direct traces.");
                Func<string,string,bool> adjacent=(first,second)=>steps.Zip(steps.Skip(1),(a,b)=>a.Contains(first)&&b.Contains(second)).Any(ok=>ok);
                if(level.id==141)check(adjacent("This row belongs","in column "),"Row lock immediately opens a column single.");
                if(level.id==142)check(adjacent("in column ","This row belongs"),"Column single immediately opens a row reservation.");
                if(level.id==143)check(steps.Zip(steps.Skip(1).Zip(steps.Skip(2),(b,c)=>new[]{b,c}),(a,pair)=>a.StartsWith("Every possible queen in column ")&&a.Contains("This color belongs")&&pair[0].StartsWith("Only ")&&pair[1].StartsWith("Only ")&&pair[1].Contains("in region ")).Any(ok=>ok),"Column-to-color lock opens a line single then a region single.");
                if(level.id==144)check(adjacent("in region ","This row belongs"),"Region single immediately opens a row reservation.");
                if(level.id==147)check(adjacent(" touches ","This color belongs"),"Shared-touch exclusion opens a line-to-color reservation.");
                if(level.id==148)check(adjacent("in region ","This column belongs"),"Central region single opens an edge column reservation.");
                if(level.id==149)
                {
                    var starts=Enumerable.Range(0,level.regions.Length).Where(c=>level.regions.Count(v=>v==level.regions[c])==1).ToArray();
                    check(starts.Length>=2,"Two independent opening region singles.");
                    foreach(var order in new[]{starts.Take(2).ToArray(),starts.Take(2).Reverse().ToArray()})
                    {
                        var alternate=new QueensPuzzle(level);
                        foreach(int opening in order){alternate.Cycle(opening);alternate.Cycle(opening);}
                        for(int i=0;i<level.size*level.size*3&&!alternate.Solved;i++)
                        {
                            int next;string hint=alternate.Hint(out next);check(next>=0,"Either opening order retains a logical finish.");
                            if(hint.StartsWith("Only ")){alternate.Cycle(next);alternate.Cycle(next);}else alternate.Cycle(next);
                        }
                        check(alternate.Solved,"Both opening orders complete Level 149.");
                    }
                }
                if(level.id==150)check(steps.Count==level.size+2&&steps.Any(h=>h.Contains(" belongs"))&&steps.Any(h=>h.Contains(" touches ")||h.Contains(" conflicts ")),"Checkpoint has one reservation and one all-candidate exclusion.");
                if(level.id==152)
                {
                    var opening=steps.TakeWhile(h=>!h.StartsWith("Only ")).ToArray();
                    check(opening.Length>=2&&opening.Any(h=>h.Contains("row "))&&opening.Any(h=>h.Contains("column ")),"Cross both axes before the first queen.");
                }
                if(level.id==155)check(steps.Count==level.size+2,"Short-chain recovery has two exclusions.");
                if(level.id==156)check(steps.Take(3).All(h=>h.StartsWith("Every possible queen")),"Three explained deductions before the first placement.");
                if(level.id==158)check(adjacent(" belongs"," touches "),"Reservation leads directly into shared touching.");
                if(level.id==161)check(steps.Any(h=>h.Contains("is in row 1. This row belongs")),"Corner color reserves the top row.");
                if(level.id==163)check(steps.Any(h=>h.Contains("is in column 1. This column belongs")),"Left-edge color reserves the first column.");
                if(level.id==164)check(steps.Zip(steps.Skip(1),(a,b)=>a.Contains(" touches ")&&b.StartsWith("Only ")&&b.Contains("in column ")).Any(ok=>ok),"Right-side touching reveals a column single.");
                if(level.id==165||level.id==175||level.id==185)check(steps.Count==level.size+1,"Edge and center recoveries have one exclusion.");
                if(level.id==172)check(steps.Select((h,i)=>new{h,i}).Any(s=>s.h.Contains("This row belongs")&&steps.Skip(s.i+1).Any(h=>h.Contains("This column belongs"))),"Edge row interaction precedes edge column interaction.");
                if(level.id==184)check(steps.Any(h=>h.StartsWith("Every possible queen in region ")&&h.Contains(" touches ")),"First seven-by-seven board uses an explained color neighborhood.");
                if(level.id==188)check(steps.Any(h=>h.Contains("This color belongs")),"A surrounding line reserves the central color.");
                if(level.id==190)check(steps.Any(h=>h.Contains("This row belongs"))&&steps.Any(h=>h.Contains("This color belongs"))&&steps.Any(h=>h.Contains(" touches ")),"Center checkpoint combines row, color, and touching deductions.");
                if(level.id>=201&&level.id<=220)check(steps.Any(h=>h.StartsWith("Regions ")&&h.Contains("only in rows ")),"Row-pair chapter uses its new deduction: "+level.id);
                if(level.id>=221&&level.id<=240)check(steps.Any(h=>h.StartsWith("Regions ")&&h.Contains("only in columns ")),"Column-pair chapter uses its new deduction: "+level.id);
                if(level.id==195)check(steps.Count<=level.size+1,"Center recovery keeps a short finish.");
                if(level.id==205||level.id==215||level.id==225)check(steps.Count<=level.size+6,"Pair recovery keeps a short trace with a single pair relationship.");
                if(level.id==216)check(steps.Select((h,i)=>new{h,i}).Where(s=>s.h.StartsWith("Regions ")).Any(s=>steps.Skip(s.i+1).TakeWhile(h=>!h.StartsWith("Only ")).Any(h=>h.Contains("This color belongs"))),"Pair leads to a color lock before the next queen.");
                if(level.id>=241&&level.id<=260)check(steps.Any(h=>h.StartsWith("Rows ")||h.StartsWith("Columns ")),"Line-pair chapter needs the new explained deduction: "+level.id);
                if(level.id==252)check(steps.Any(h=>h.StartsWith("Columns ")),"Transpose uses columns reserving rows.");
                if(level.id==235||level.id==245||level.id==255)check(steps.Count<=level.size+(level.id==235?6:8),"New pair recoveries have short traces.");
                if(level.id==265)check(steps.Count<=level.size+5,"Boundary recovery has a short trace.");
                if(level.id>=261&&level.id<=269&&level.id!=264)check(steps.Any(h=>h.StartsWith("Every possible queen in region ")&&(h.Contains(" touches ")||h.Contains(" conflicts "))),"Boundary chapter explains all candidates of a color: "+level.id);
                if(level.id==264)check(steps.Any(h=>h.Contains("same column")&&h.Contains("same color")&&h.Contains(" conflicts ")),"Mixed-color line explains the right-side column/color exclusion.");
                if(level.id==227)
                {
                    check(level.revision>=2&&steps.Count<=level.size+10,"Revised Level 227 has a shorter verified finish.");
                    var previousSave=puzzle.Capture();previousSave.revision=1;
                    var clean=new QueensPuzzle(level);check(!clean.Restore(previousSave)&&clean.Cells.All(v=>v==0),"Old Level 227 marks cannot restore into the replacement.");
                }
                if(level.id==339)
                {
                    check(level.revision>=2&&steps.Count<=level.size+14,"Revised Level 339 has a shorter logical path.");
                    var oldSave=puzzle.Capture();oldSave.revision=1;
                    var clean=new QueensPuzzle(level);check(!clean.Restore(oldSave)&&clean.Cells.All(v=>v==0),"Previous Level 339 marks cannot restore into the replacement.");
                    var blocked=new QueensPuzzle(level);blocked.Cycle(level.solution[0]);
                    var before=blocked.Capture();int ignored;var answer=level.solution;
                    try
                    {
                        level.solution=new int[0];
                        check(blocked.Hint(out ignored).StartsWith("Your queens or X marks leave no legal completion")&&ignored<0,"Impossible X marks receive free recovery guidance without consulting the stored answer.");
                        check(blocked.Cells.SequenceEqual(before.cells),"Recovery guidance never deletes player marks.");
                    }
                    finally{level.solution=answer;}
                    blocked.Undo();check(blocked.Hint(out ignored).StartsWith("Only ")&&ignored>=0,"Undo restores an actionable hint on revised Level 339.");
                    blocked=new QueensPuzzle(level);int wrong=Enumerable.Range(0,level.regions.Length).First(c=>!level.solution.Contains(c));blocked.Cycle(wrong);blocked.Cycle(wrong);
                    check(blocked.ConflictCells().Count==0&&blocked.Hint(out ignored).StartsWith("The queen at ")&&ignored==wrong,"A locally legal but impossible queen receives a specific correction.");
                }
                if(level.id>=271&&level.id<=280)check(steps.Any(h=>h.StartsWith("Every possible queen in region ")&&(h.Contains(" touches ")||h.Contains(" conflicts "))),"Boundary chapter uses a justified color exclusion: "+level.id);
                if(level.id==275||level.id==285||level.id==295)check(steps.Count<=level.size+4,"Boundary and mirror recoveries keep short traces.");
                if(level.id==305)check(steps.Count<=level.size+7,"No-tiny-color recovery has a short reservation-led trace.");
                if(level.id>=301&&level.id<=320)
                {
                    check(Enumerable.Range(0,level.size).All(k=>level.regions.Count(v=>v==k)>=3),"No Tiny Shortcuts: every color has at least three cells.");
                    check(!steps[0].StartsWith("Only "),"No Tiny Shortcuts starts with a justified exclusion.");
                }
                if(level.id==301)check(steps[0].Contains("This row belongs")||steps[0].Contains("This column belongs"),"First no-tiny-color puzzle starts with a color reservation.");
                if(level.id==302)check(steps.TakeWhile(h=>!h.StartsWith("Only ")).Any(h=>h.Contains(" touches ")),"Lower pair supplies shared touching before the first queen.");
                if(level.id==303)check(steps.TakeWhile(h=>!h.StartsWith("Only ")).Any(h=>h.Contains("This color belongs")),"Line-to-color lock opens the left-side puzzle.");
                if(level.id==306)check(steps.Any(h=>h.StartsWith("Regions ")&&h.Contains("only in rows ")),"Eight-by-eight staircase uses a row color-pair.");
                if(level.id==307)check(steps.Any(h=>h.StartsWith("Regions ")&&h.Contains("only in columns ")),"Eight-by-eight elbows use a column color-pair.");
                if(level.id==310)
                {
                    var opening=steps.TakeWhile(h=>!h.StartsWith("Only ")).ToArray();
                    check(opening.Any(h=>h.Contains("This row belongs")||h.Contains("This column belongs"))&&opening.Any(h=>h.Contains(" touches ")),"Final checkpoint needs reservation and touching before the first queen.");
                }
                if(level.id>=321&&level.id<=360)check(steps.Any(h=>h.StartsWith("Regions ")&&h.Contains("Their three queens")&&h.Contains(level.id<=340?"only in rows ":"only in columns ")),"Triple chapter uses its explained deduction: "+level.id);
                if(level.id==315||level.id==325||level.id==335||level.id==345)check(steps.Count<=level.size+9,"New recovery boards keep shorter deduction paths.");
                if(level.id==355||level.id==365||level.id==375||level.id==385)check(steps.Count<=level.size+9,"New recovery puzzles have shorter solve paths.");
                if(level.id==361||level.id==367||level.id==371)check(steps.Any(h=>h.StartsWith("Rows ")||h.StartsWith("Columns ")),"Crossroads line-pair board uses its documented technique.");
                if(level.id==395||level.id==405||level.id==415||level.id==425)check(steps.Count<=level.size+9,"New recovery puzzles keep short paths.");
                if(level.id==435||level.id==445||level.id==455||level.id==465)check(steps.Count<=level.size+9,"New recovery puzzles keep short paths.");
                if(level.id==475||level.id==485||level.id==495)check(steps.Count<=level.size+3,"Final recovery puzzles keep short paths.");
                if(level.id>=31)
                {
                    var probe=new QueensPuzzle(level);int expectedTarget;string expected=probe.Hint(out expectedTarget);
                    var solution=level.solution;
                    try{level.solution=new int[0];int actual;check(probe.Hint(out actual)==expected&&actual==expectedTarget,"Hints use rules rather than the stored answer.");}
                    finally{level.solution=solution;}
                }
                var restored=new QueensPuzzle(level);check(restored.Restore(puzzle.Capture())&&restored.Solved,"Solved save resumes.");
                File.WriteAllText("Docs/level-"+level.id+"-deductions.txt",string.Join("\n",steps)+"\n");
            }
            var drag=new QueensPuzzle(levels[2]);
            drag.Cycle(4);drag.Cycle(4); // A player queen must survive painting.
            drag.Cycle(5); // A previous X must survive undoing the subsequent stroke.
            drag.BeginMarkStroke();
            check(drag.MarkEmpty(0)&&drag.MarkEmpty(1)&&drag.MarkEmpty(2)&&drag.MarkEmpty(3),"Stroke paints four empty cells.");
            check(!drag.MarkEmpty(4)&&drag.Cells[4]==2,"Painting does not replace a queen.");
            check(!drag.MarkEmpty(5)&&drag.Cells[5]==1,"Painting does not toggle an X.");
            check(!drag.MarkEmpty(-1)&&!drag.MarkEmpty(99),"Outside-board paint is ignored.");
            drag.EndMarkStroke();drag.Undo();
            check(drag.Cells.Take(4).All(v=>v==0)&&drag.Cells[4]==2&&drag.Cells[5]==1,"One Undo restores the entire stroke and previous state.");
            var fixedDrag=new QueensPuzzle(levels[0]);fixedDrag.BeginMarkStroke();
            check(!fixedDrag.MarkEmpty(7)&&!fixedDrag.MarkEmpty(14),"Drag preserves fixed tutorial queens.");
            fixedDrag.EndMarkStroke();check(!fixedDrag.CanUndo,"An unchanged stroke adds no Undo step.");
            drag.BeginMarkStroke();
            check(drag.EraseMark(5)&&drag.Cells[5]==0,"Erase removes an X.");
            check(!drag.EraseMark(4)&&drag.Cells[4]==2,"Erase preserves queens.");
            check(!drag.EraseMark(0)&&drag.Cells[0]==0,"Erase leaves empty squares empty.");
            drag.EndMarkStroke();drag.Undo();check(drag.Cells[5]==1,"One Undo restores an erased mark.");
            string result="PASS: "+assertions+" puzzle assertions. Two guided tutorials and "+(levels.Length-2)+" normal empty-board puzzles; all uniquely solvable by rule deductions. Undo/Clear, fixed queens, and save revisions validated.\n";
            File.WriteAllText("Docs/validation-results.txt",result);Debug.Log(result);
        }
    }
    [InitializeOnLoad]
    public static class QueensProjectSettings
    {
        static QueensProjectSettings(){EditorApplication.delayCall+=()=>{
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait=true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
            PlayerSettings.allowedAutorotateToLandscapeLeft=false;
            PlayerSettings.allowedAutorotateToLandscapeRight=false;
        };}
    }
}
